using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimationLibWidgets
{
	public class AnimationDropdownItem : DropdownItem<Animation>
	{
		public Label AnimationName { get; private set; }

		public AnimationDropdownItem(Animation animation, IDropdown<Animation> owner, IScreen screen) : base(animation, owner)
		{
			Vertical = VerticalAlignment.Center;
			Horizontal = HorizontalAlignment.Center;
			Size = new Vector2(350f, 48f);
			Clickable = false;

			AnimationName = new Label(animation.Name, screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center
			};

			AddItem(AnimationName);
		}

		public AnimationDropdownItem(AnimationDropdownItem inst) : base(inst)
		{
			AnimationName = inst.AnimationName;
		}

		/// <summary>
		/// Get a deep copy of this item
		/// </summary>
		/// <returns></returns>
		public override IScreenItem DeepCopy()
		{
			return new AnimationDropdownItem(this);
		}
	}
}
