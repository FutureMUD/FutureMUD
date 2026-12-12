namespace MudClientBlazor.Services;

public sealed record LoginAliasCommandStep(string Command, bool IsPassword = false)
{
	public bool EchoCommand => !IsPassword;
	public bool LogCommandText => !IsPassword;
	public bool AddToHistory => !IsPassword;
	public bool DelayAfterCommand { get; init; }
	public override string ToString() => IsPassword ? "[password]" : Command;
}

public static class LoginAliasCommandSequence
{
	public static IReadOnlyList<LoginAliasCommandStep> Build(LoginAliasSettings login)
	{
		ArgumentNullException.ThrowIfNull(login);

		var steps = new List<LoginAliasCommandStep>(3);
		if (!string.IsNullOrWhiteSpace(login.InitialCommand))
		{
			steps.Add(new LoginAliasCommandStep(login.InitialCommand));
		}

		if (!string.IsNullOrWhiteSpace(login.Username))
		{
			steps.Add(new LoginAliasCommandStep(login.Username));
		}

		if (!string.IsNullOrEmpty(login.Password))
		{
			steps.Add(new LoginAliasCommandStep(login.Password, IsPassword: true));
		}

		for (var i = 0; i < steps.Count - 1; i++)
		{
			steps[i] = steps[i] with { DelayAfterCommand = true };
		}

		return steps;
	}
}
