using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a combobox that lists all the bones in the model.
	/// </summary>
	public class BoneDropdown : Dropdown<Bone>
	{
		private bool AddNull { get; set; }

		private bool AddGarmentBones { get; set; }

		public BoneDropdown(IScreen screen, bool addNull = false, bool addGarmentBones = false) : base(screen)
		{
			AddNull = addNull;
			AddGarmentBones = addGarmentBones;
		}

		/// <summary>
		/// Add all the bones in an animation container to the control.
		/// </summary>
		/// <param name="container">animation container holding all the bones</param>
		public void AddData(AnimationContainer container)
		{
			if (null == container ||
				null == container.Skeleton ||
				null == container.Skeleton.RootBone)
			{
				return;
			}

			//clear out all the current items
			Clear();

			if (AddNull)
			{
				AddDropdownItem(null);
			}

			AddBone(container.Skeleton.RootBone);
		}

		/// <summary>
		/// recursive function to add all bones to the combo box
		/// </summary>
		/// <param name="bone">the bone to add to the combo box, followed by all its child bones</param>
		private void AddBone(Bone bone)
		{
			//don't add garment bones or their chilren!
			if (!AddGarmentBones && bone.IsGarment)
			{
				return;
			}

			AddDropdownItem(bone);

			//add all the child dudes
			foreach (var child in bone.Bones)
			{
				AddBone(child);
			}
		}

		private void AddDropdownItem(Bone bone)
		{
			//add this dude
			var dropitem = new DropdownItem<Bone>(bone, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 48f)
			};

			if (null != bone)
			{
				var label = new Label(bone.Name, Screen.Content, FontSize.Small)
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
