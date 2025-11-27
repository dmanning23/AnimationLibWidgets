using AnimationLib;
using InputHelper;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System.Threading.Tasks;

namespace AnimationLibWidgets
{
	public class ImageNameMessageBox : MessageBoxScreen
	{
		readonly Bone _bone;
		readonly AnimationLib.Image _image;
		public TextEdit ImageName { get; set; }

		public ImageNameMessageBox(Bone bone, AnimationLib.Image image) : base("Image name:", "")
		{
			_bone = bone;
			_image = image;
		}

		protected override async Task AddAdditionalControls()
		{
			await base.AddAdditionalControls();

			//add a shim between the text and the buttons
			ControlStack.AddItem(new Shim() { Size = new Vector2(0, 16f) });

			//add the edit box to change the language resource
			ImageName = new TextEdit(null != _image ? _image.Name : "", Content, FontSize.Small)
			{
				Size = new Vector2(768f, 32f),
				Horizontal = HorizontalAlignment.Center,
				Vertical = VerticalAlignment.Center,
				HasBackground = true
			};
			OnSelect += OnSetImageName;

			//add the dropdown to the controlstack
			ControlStack.AddItem(ImageName);
		}

		protected override bool Validate()
		{
			if (-1 != _bone.GetImageIndex(ImageName.Text))
			{
				var errorScreen = new OkScreen($"The bone {_bone.Name} already contains an image with the name {ImageName.Text}.");
				ScreenManager.AddScreen(errorScreen);
				return false;
			}
			else
			{
				return true;
			}
		}

		private void OnSetImageName(object obj, ClickEventArgs e)
		{
			if (null != _image)
			{
				_image.Name = ImageName.Text;
			}
		}
	}
}
