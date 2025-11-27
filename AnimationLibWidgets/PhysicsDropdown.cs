using AnimationLib;
using CollisionBuddy;
using MenuBuddy;
using Microsoft.Xna.Framework;

namespace AnimationLibWidgets
{
	public class PhysicsDropdown : Dropdown<ICollidable>
	{
		public PhysicsDropdown(IScreen screen) : base(screen)
		{
			OnClick += CreateDropdownList;
		}

		/// <summary>
		/// Add all the Joints in a bone to the control.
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

			var image = bone.GetCurrentImage();
			if ((image != null) &&
				((image.Circles.Count > 0) || (image.Lines.Count > 0)))
			{
				int i = 0;

				//add circles to the combo box
				foreach (var circle in image.Circles)
				{
					//add this dude
					var dropitem = new DropdownItem<ICollidable>(circle, this)
					{
						Vertical = VerticalAlignment.Center,
						Horizontal = HorizontalAlignment.Center,
						Size = new Vector2(350f, 48f),
						Clickable = false
					};

					var label = new Label("Circle " + i.ToString(), Screen.Content, FontSize.Small)
					{
						Vertical = VerticalAlignment.Center,
						Horizontal = HorizontalAlignment.Center
					};

					dropitem.AddItem(label);
					AddDropdownItem(dropitem);

					i++;
				}

				//add lines to the combo box
				foreach (var line in image.Lines)
				{
					//add this dude
					var dropitem = new DropdownItem<ICollidable>(line, this)
					{
						Vertical = VerticalAlignment.Center,
						Horizontal = HorizontalAlignment.Center,
						Size = new Vector2(350f, 48f),
						Clickable = false
					};

					var label = new Label("Line " + i.ToString(), Screen.Content, FontSize.Small)
					{
						Vertical = VerticalAlignment.Center,
						Horizontal = HorizontalAlignment.Center
					};

					dropitem.AddItem(label);
					AddDropdownItem(dropitem);

					i++;
				}

				//set the current selection of the combo box
				SelectedIndex = 0;
			}
		}
	}
}
