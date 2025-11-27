using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace AnimationLibWidgets
{
	public class BoneTypeDropdown : Dropdown<EBoneType>
	{
		public BoneTypeDropdown(IScreen screen) : base(screen)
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

			var boneTypes = Enum.GetValues(typeof(EBoneType)).OfType<EBoneType>().ToList();

			foreach (var boneType in boneTypes)
			{
				AddDropdownItem(boneType);
			}

			SelectedItem = bone.BoneType;
		}

		private void AddDropdownItem(EBoneType boneType)
		{
			//add this dude
			var dropitem = new DropdownItem<EBoneType>(boneType, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 36f),
				Clickable = false
			};

			var label = new Label(boneType.ToString(), Screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center
			};

			dropitem.AddItem(label);
			AddDropdownItem(dropitem);
		}
	}
}
