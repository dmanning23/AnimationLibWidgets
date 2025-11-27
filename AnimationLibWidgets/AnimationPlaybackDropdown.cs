using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace AnimationLibWidgets
{
	public class AnimationPlaybackDropdown : Dropdown<EPlayback>
	{
		public AnimationPlaybackDropdown(IScreen screen) : base(screen)
		{
			OnClick += CreateDropdownList;

			//clear out all the current items
			Clear();

			var playbackTypes = Enum.GetValues(typeof(EPlayback)).OfType<EPlayback>().ToList();

			foreach (var playbackType in playbackTypes)
			{
				AddDropdownItem(playbackType);
			}

			SelectedItem = EPlayback.Forwards;
		}

		private void AddDropdownItem(EPlayback playbackType)
		{
			//add this dude
			var dropitem = new DropdownItem<EPlayback>(playbackType, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 48f),
				Clickable = false
			};

			var label = new Label(playbackType.ToString(), Screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center
			};

			dropitem.AddItem(label);
			AddDropdownItem(dropitem);
		}
	}
}
