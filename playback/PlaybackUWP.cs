using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.Media;
using Windows.Media.Audio;
using Windows.Media.MediaProperties;
using Windows.Media.Render;
using lib.audio.playback;
using sink_api;

namespace playback_uwp
{
    public sealed class PlaybackUWP : IPlayback
    {
        private AudioGraph _graph;
        private AudioFrameInputNode _inputNode;
        private AudioDeviceOutputNode _outputNode;

        private readonly ConcurrentQueue<AudioFrame> _pendingFrames = new ConcurrentQueue<AudioFrame>();
        private readonly AutoResetEvent _frameConsumedEvent = new AutoResetEvent(false);

        private volatile bool _started;
        private volatile bool _disposed;

        private int _bytesPerFrame;
        private int _channels;
        private int _sampleRate;

        public PlaybackUWP()
        {
            Task.Run(InitializeAudioGraph).GetAwaiter().GetResult();
        }

        private async Task InitializeAudioGraph()
        {
            var settings = new AudioGraphSettings(AudioRenderCategory.Media)
            {
                QuantumSizeSelectionMode = QuantumSizeSelectionMode.LowestLatency
            };

            var graphResult = await AudioGraph.CreateAsync(settings);
            if (graphResult.Status != AudioGraphCreationStatus.Success)
                throw new Exception("AudioGraph creation failed");

            _graph = graphResult.Graph;

            var outputResult = await _graph.CreateDeviceOutputNodeAsync();
            if (outputResult.Status != AudioDeviceNodeCreationStatus.Success)
                throw new Exception("Output node creation failed");

            _outputNode = outputResult.DeviceOutputNode;
        }

        public void Init(OutputAudioFormat audioFormat)
        {
            _sampleRate = (int) audioFormat.getSampleRate();
            _channels = audioFormat.getChannels();

            _bytesPerFrame = sizeof(short) * _channels;

            var encoding = AudioEncodingProperties.CreatePcm(
                (uint)_sampleRate,
                (uint)_channels,
                16);

            _inputNode = _graph.CreateFrameInputNode(encoding);
            _inputNode.AddOutgoingConnection(_outputNode);

            _inputNode.QuantumStarted += OnQuantumStarted;
            _inputNode.AudioFrameCompleted += OnFrameCompleted;
        }

        public void Start()
        {
            if (_started)
                return;

            _inputNode.Start();
            _graph.Start();
            _started = true;
        }

        public void Suspend()
        {
            _graph?.Stop();
        }

        public void Resume()
        {
            _graph?.Start();
        }

        public void SetVolume(float volume)
        {
            _inputNode.OutgoingGain = Math.Clamp(volume, 0f, 1f);
        }

        public void Write(byte[] buffer, int offset, int count)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(PlaybackUWP));

            var frame = CreateFrame(buffer, offset, count);
            _pendingFrames.Enqueue(frame);
        }

        private AudioFrame CreateFrame(byte[] buffer, int offset, int count)
        {
            var frame = new AudioFrame((uint)count);

            var audioBuffer = frame.LockBuffer(AudioBufferAccessMode.Write);
            var reference = audioBuffer.CreateReference();

            var access = (IMemoryBufferByteAccess)reference;
            access.GetBuffer(out IntPtr data, out uint capacity);

            if (count > capacity)
                throw new ArgumentOutOfRangeException(nameof(count));

            Marshal.Copy(buffer, offset, data, count);

            return frame;
        }
        private void OnQuantumStarted(AudioFrameInputNode sender, FrameInputNodeQuantumStartedEventArgs args)
        {
            while (_pendingFrames.TryDequeue(out var frame))
            {
                sender.AddFrame(frame);
            }
        }

        private void OnFrameCompleted(
            AudioFrameInputNode sender,
            AudioFrameCompletedEventArgs args)
        {
            _frameConsumedEvent.Set();
        }

        public void Flush()
        {
            // Block until queue is empty AND all frames consumed
            while (!_pendingFrames.IsEmpty)
            {
                _frameConsumedEvent.WaitOne();
            }

            // Ensure final frames are rendered
            _frameConsumedEvent.WaitOne();
        }

        public void Clear()
        {
            while (_pendingFrames.TryDequeue(out _)) { }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            _inputNode?.Stop();
            _graph?.Stop();

            _inputNode?.Dispose();
            _outputNode?.Dispose();
            _graph?.Dispose();

            _frameConsumedEvent.Dispose();
        }
    }

    [ComImport]
    [Guid("5B0D3235-4DBA-4D44-865E-8F1D0E4FD04D")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMemoryBufferByteAccess
    {
        void GetBuffer(out IntPtr buffer, out uint capacity);
    }
}