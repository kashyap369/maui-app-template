namespace AppTemplate.Core.Common;

/// <summary>
/// The five states every data-driven screen can be in. Drive the <c>StateView</c> organism with it
/// instead of juggling IsLoading / HasError / IsEmpty booleans that can contradict each other.
/// </summary>
public enum ScreenState
{
    Idle,
    Loading,
    Content,
    Empty,
    Error,
}
