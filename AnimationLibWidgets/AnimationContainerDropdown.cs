using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a combo box that has a list of animation containers
	/// </summary>
	public class AnimationContainerDropdown : Dropdown<AnimationContainer>
	{
		public AnimationContainerDropdown(IScreen screen) : base(screen)
		{
			OnClick += CreateDropdownList;
		}

		/// <summary>
		/// Add all the animations from an object to this list box
		/// </summary>
		/// <param name="container">the dude to add all the animations to the listbox</param>
		public void AddData(AnimationContainer container)
		{
			if (null == container)
			{
				return;
			}

			//add this dude
			var dropitem = new DropdownItem<AnimationContainer>(container, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 48f),
				Clickable = false,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.None),
			};

			var label = new Label(container.Name, Screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.None),
			};

			dropitem.AddItem(label);
			AddDropdownItem(dropitem);
		}

		public void AddData(Garment garment)
		{
			if (null == garment)
			{
				return;
			}

			//add all the garment fragments to the combo box
			foreach (GarmentFragment fragment in garment.Fragments)
			{
				AddData(fragment.AnimationContainer);
			}
		}
	}
}
