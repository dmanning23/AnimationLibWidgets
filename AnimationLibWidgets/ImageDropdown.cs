using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using Image = AnimationLib.Image;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a combobox that lists all the images in a bone.
	/// </summary>
	public class ImageDropdown : Dropdown<Image>
	{
		public ImageDropdown(IScreen screen) : base(screen)
		{
			OnClick += CreateDropdownList;
		}

		/// <summary>
		/// Add all the images in a bone to the control.
		/// </summary>
		/// <param name="bone">selected bone</param>
		public void AddData(Bone bone)
		{
			if (null == bone)
			{
				return;
			}

			//clear out all the current items
			Clear();

			CreateDropdownItem(null);

			foreach (var image in bone.Images)
			{
				CreateDropdownItem(image);
			}

			//Set the current selected image
			SelectedItem = bone.GetCurrentImage();
		}

		private void CreateDropdownItem(Image image)
		{
			//add this dude
			var dropitem = new DropdownItem<Image>(image, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 48f),
				Clickable = false
			};

			if (null != image)
			{
				var label = new Label(image.Name, Screen.Content, FontSize.Small)
				{
					Vertical = VerticalAlignment.Center,
					Horizontal = HorizontalAlignment.Center
				};
				dropitem.AddItem(label);
			}

			AddDropdownItem(dropitem);
		}
	}
}
