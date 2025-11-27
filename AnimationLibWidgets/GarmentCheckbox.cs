using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimationLibWidgets
{
	public class GarmentCheckbox : RelativeLayout
	{
		ICheckbox _checkbox;
		Garment _garment;

		public GarmentCheckbox(Garment garment, ContentManager content)
		{
			Size = new Vector2(360f, 32f);
			Horizontal = HorizontalAlignment.Left;
			Vertical = VerticalAlignment.Top;
			_garment = garment;

			var layout = new StackLayout(StackAlignment.Left)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
			};

			_checkbox = new Checkbox(_garment.IsAdded)
			{
				Size = new Vector2(16f, 16f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
				Highlightable = true,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
			};
			layout.AddItem(_checkbox);
			_checkbox.OnClick += _checkbox_OnClick;

			layout.AddItem(new Shim(16, 16));

			layout.AddItem(new Label(garment.Name, content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Right,
					Vertical = VerticalAlignment.Center,
					Highlightable = false,
					TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				});
				
			layout.AddItem(new Shim(16, 0));

			AddItem(layout);
		}

		private void _checkbox_OnClick(object sender, InputHelper.ClickEventArgs e)
		{
			if (_checkbox.IsChecked)
			{
				_garment.AddToSkeleton();
			}
			else
			{
				_garment.RemoveFromSkeleton();
			}
		}
	}
}
