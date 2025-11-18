using System;
using System.Threading.Tasks;
using System.Windows.Input;

public class RelayCommand : ICommand
{
	private readonly Func<object, Task> _executeAsync;
	private readonly Action<object> _execute;
	private readonly Func<object, bool> _canExecute;

	public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
	{
		_execute = execute;
		_canExecute = canExecute;
	}

	public RelayCommand(Func<object, Task> executeAsync, Func<object, bool> canExecute = null)
	{
		_executeAsync = executeAsync;
		_canExecute = canExecute;
	}

	public event EventHandler CanExecuteChanged
	{
		add => CommandManager.RequerySuggested += value;
		remove => CommandManager.RequerySuggested -= value;
	}

	public bool CanExecute(object parameter)
	{
		return _canExecute == null || _canExecute(parameter);
	}

	public async void Execute(object parameter)
	{
		if (_execute != null)
			_execute(parameter);
		else if (_executeAsync != null)
			await _executeAsync(parameter);
	}
}
