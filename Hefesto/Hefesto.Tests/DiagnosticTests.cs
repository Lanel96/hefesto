using System.Windows.Forms;
using Hefesto.Gui;
using Xunit;
using Xunit.Abstractions;

namespace Hefesto.Tests;

[Collection("WinForms")]
public class DiagnosticTests
{
    private readonly ITestOutputHelper _out;

    public DiagnosticTests(ITestOutputHelper output) => _out = output;

    [Fact]
    public void Dump_LoginFormControlTree()
    {
        using var form = new LoginForm();
        var handle = form.Handle;

        _out.WriteLine($"form.Controls.Count = {form.Controls.Count}");
        foreach (Control c in form.Controls)
        {
            _out.WriteLine($"- {c.GetType().Name}: Dock={c.Dock}, Size={c.Size}, Name={c.Name}");
            foreach (Control cc in c.Controls)
            {
                _out.WriteLine($"  - {cc.GetType().Name}: Dock={cc.Dock}, Size={cc.Size}");
            }
        }
        Assert.True(form.Controls.Count >= 2);
    }
}