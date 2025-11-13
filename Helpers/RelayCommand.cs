using System;
using System.Windows.Input;

namespace OFG.Helpers
{
    /// <summary>
    /// Simple relay command for WPF ICommand usage.
    /// Supports parameterless and parameterized actions and optional can-execute predicates.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action execute)
            : this(o => execute(), null)
        {
        }

        public RelayCommand(Action execute, Func<bool> canExecute)
            : this(o => execute(), canExecute == null ? (Func<object, bool>)null : (o => canExecute()))
        {
        }

        public RelayCommand(Action<object> execute)
            : this(execute, null)
        {
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        // Use CommandManager.RequerySuggested so WPF will automatically refresh command states
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Manually trigger a re-evaluation of CanExecute.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

    /// <summary>
    /// Strongly-typed variant of RelayCommand.
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Predicate<T> _canExecute;

        public RelayCommand(Action<T> execute)
            : this(execute, null)
        {
        }

        public RelayCommand(Action<T> execute, Predicate<T> canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (_canExecute == null) return true;
            if (parameter == null && typeof(T).IsValueType)
            {
                // boxed default(T) may be null for nullable/reference types handling,
                // for value types we construct default to evaluate predicate.
                return _canExecute(default(T));
            }

            if (parameter is T t)
            {
                return _canExecute(t);
            }

            try
            {
                // attempt conversion
                var converted = (T)Convert.ChangeType(parameter, typeof(T));
                return _canExecute(converted);
            }
            catch
            {
                return false;
            }
        }

        public void Execute(object parameter)
        {
            if (parameter is T t)
            {
                _execute(t);
                return;
            }

            try
            {
                var converted = (T)Convert.ChangeType(parameter, typeof(T));
                _execute(converted);
            }
            catch
            {
                // if conversion fails and T is reference type, attempt null/default
                if (default(T) == null)
                {
                    _execute(default(T));
                }
                else
                {
                    throw;
                }
            }
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}