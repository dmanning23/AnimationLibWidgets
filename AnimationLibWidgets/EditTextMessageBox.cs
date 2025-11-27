using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System.Threading.Tasks;

namespace AnimationLibWidgets
{
	public class EditTextMessageBox : MessageBoxScreen
	{
		public TextEdit Text { get; set; }
		private string _initialValue;

		public EditTextMessageBox(string message, string initialValue) : base(message, "")
		{
			_initialValue = initialValue;
		}

		protected override async Task AddAdditionalControls()
		{
			await base.AddAdditionalControls();

			//add a shim between the text and the buttons
			ControlStack.AddItem(new Shim() { Size = new Vector2(0, 16f) });

			//add the edit box to change the language resource
			Text = new TextEdit(_initialValue, Content, FontSize.Small)
			{
				Size = new Vector2(768f, 32f),
				Horizontal = HorizontalAlignment.Center,
				Vertical = VerticalAlignment.Center,
				HasBackground = true
			};

			//add the dropdown to the controlstack
			ControlStack.AddItem(Text);
		}
	}
}
