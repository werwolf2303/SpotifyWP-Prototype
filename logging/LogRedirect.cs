using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Core;
using Windows.UI.Xaml.Controls;

namespace SpotifyWP.logging
{
    public class LogRedirect : TextWriter
    {
        private readonly TextBlock _output;

        public LogRedirect(TextBlock output)
        {
            _output = output;
            _output.Text += "\nConsole Output\n\n";
        }

        public override Encoding Encoding => Encoding.UTF8;

        private void Append(string text)
        {
            if (text == null)
                return;

            if (_output.Dispatcher.HasThreadAccess)
            {
                _output.Text += text;
            }
            else
            {
                _output.Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () => _output.Text += text);
            }
        }

        private void AppendLine(string text)
        {
            Append((text ?? string.Empty) + Environment.NewLine);
        }

        public override void WriteLine(string value)
        {
            AppendLine(value);
        }

        public override void Write(bool value) => Append(value.ToString());

        public override void Write(char value) => Append(value.ToString());

        public override void Write(char[] buffer) => Append(buffer == null ? null : new string(buffer));

        public override void Write(char[] buffer, int index, int count) =>
            Append(buffer == null ? null : new string(buffer, index, count));

        public override void Write(decimal value) => Append(value.ToString());

        public override void Write(double value) => Append(value.ToString());

        public override void Write(int value) => Append(value.ToString());

        public override void Write(long value) => Append(value.ToString());

        public override void Write(object value) => Append(value?.ToString());

        public override void Write(float value) => Append(value.ToString());

        public override void Write(string value) => Append(value);

        public override void Write(string format, object arg0) => Append(string.Format(format, arg0));

        public override void Write(string format, object arg0, object arg1) =>
            Append(string.Format(format, arg0, arg1));

        public override void Write(string format, object arg0, object arg1, object arg2) =>
            Append(string.Format(format, arg0, arg1, arg2));

        public override void Write(string format, params object[] arg) => Append(string.Format(format, arg));

        public override void Write(uint value) => Append(value.ToString());

        public override void Write(ulong value) => Append(value.ToString());

        public override Task WriteAsync(char value)
        {
            Append(value.ToString());
            return Task.CompletedTask;
        }

        public override Task WriteAsync(char[] buffer, int index, int count)
        {
            Append(buffer == null ? null : new string(buffer, index, count));
            return Task.CompletedTask;
        }

        public override Task WriteAsync(string value)
        {
            Append(value);
            return Task.CompletedTask;
        }

        public override void WriteLine() => AppendLine(string.Empty);

        public override void WriteLine(bool value) => AppendLine(value.ToString());

        public override void WriteLine(char value) => AppendLine(value.ToString());

        public override void WriteLine(char[] buffer) => AppendLine(buffer == null ? null : new string(buffer));

        public override void WriteLine(char[] buffer, int index, int count) =>
            AppendLine(buffer == null ? null : new string(buffer, index, count));

        public override void WriteLine(decimal value) => AppendLine(value.ToString());

        public override void WriteLine(double value) => AppendLine(value.ToString());

        public override void WriteLine(int value) => AppendLine(value.ToString());

        public override void WriteLine(long value) => AppendLine(value.ToString());

        public override void WriteLine(object value) => AppendLine(value?.ToString());

        public override void WriteLine(float value) => AppendLine(value.ToString());

        public override void WriteLine(string format, object arg0) => AppendLine(string.Format(format, arg0));

        public override void WriteLine(string format, object arg0, object arg1) =>
            AppendLine(string.Format(format, arg0, arg1));

        public override void WriteLine(string format, object arg0, object arg1, object arg2) =>
            AppendLine(string.Format(format, arg0, arg1, arg2));

        public override void WriteLine(string format, params object[] arg) => AppendLine(string.Format(format, arg));

        public override void WriteLine(uint value) => AppendLine(value.ToString());

        public override void WriteLine(ulong value) => AppendLine(value.ToString());
    }
}