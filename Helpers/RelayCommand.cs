using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MyNewApp.Helpers
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

     public static class ObjectExtensions
    {
        public static IDictionary<string, object> ToKeyValue(this object obj, string prefix = "")
        {
            var dict = new Dictionary<string, object>();
            if (obj == null) return dict;

            foreach (var prop in obj.GetType().GetProperties())
            {
                var value = prop.GetValue(obj, null);
                string key = string.IsNullOrEmpty(prefix) ? prop.Name : $"{prefix}[{prop.Name}]";

                if (value == null)
                {
                    dict[key] = "";
                }
                else if (value is string || value.GetType().IsValueType)
                {
                    dict[key] = value;
                }
                else if (value is IEnumerable<object> enumerable)
                {
                    int index = 0;
                    foreach (var item in enumerable)
                    {
                        dict[$"{key}[{index}]"] = item?.ToString() ?? "";
                        index++;
                    }
                }
                else
                {
                    // Nested object: recurse with bracket notation
                    foreach (var nested in value.ToKeyValue(key))
                    {
                        dict[nested.Key] = nested.Value;
                    }
                }
            }

            return dict;
        }
    }

}
