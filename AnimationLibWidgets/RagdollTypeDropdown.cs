using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a combobox that lists all the images in a bone.
	/// </summary>
	public class RagdollTypeDropdown : Dropdown<RagdollType>
	{
		public RagdollTypeDropdown(IScreen screen) : base(screen)
		{
			OnClick += CreateDropdownList;

			foreach (var ragdoll in Enum.GetValues(typeof(RagdollType)))
			{
				//add this dude
				var dropitem = new DropdownItem<RagdollType>((RagdollType)ragdoll, this)
				{
					Vertical = VerticalAlignment.Center,
					Horizontal = HorizontalAlignment.Center,
					Size = new Vector2(350f, 48f),
					Clickable = false,
					TransitionObject = new WipeTransitionObject(TransitionWipeType.None),
				};

				var label = new Label(ragdoll.ToString(), screen.Content, FontSize.Small)
				{
					Vertical = VerticalAlignment.Center,
					Horizontal = HorizontalAlignment.Center,
					TransitionObject = new WipeTransitionObject(TransitionWipeType.None),
				};

				dropitem.AddItem(label);
				AddDropdownItem(dropitem);
			}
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

			//Set the current selected image
			SelectedItem = bone.AnchorJoint.Data.RagdollType;
		}
	}
}
