using AnimationLib;
using AnimationLib.Commands;
using InputHelper;
using MenuBuddy;
using Microsoft.Xna.Framework;
using UndoRedoBuddy;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This control is a combo box that includes all the animations as options.
	/// </summary>
	public class AnimationDropdown : Dropdown<Animation>
	{
		AnimationContainer _animationContainer;
		UndoRedoStack _undoStack;

		public AnimationDropdown(IScreen screen, UndoRedoStack undoStack) : base(screen)
		{
			OnClick += OnContextMenu;
			_undoStack = undoStack;
		}

		/// <summary>
		/// Add all the animations from an object to this list box
		/// </summary>
		/// <param name="container">the dude to add all the animations to the listbox</param>
		public void AddData(AnimationContainer container, IScreen screen)
		{
			if (null == container)
			{
				return;
			}

			_animationContainer = container;

			//clear out all the current items
			Clear();

			foreach (var animation in _animationContainer.Animations)
			{
				AddAnimationDropdownItem(animation.Value, screen);
			}
		}

		private AnimationDropdownItem AddAnimationDropdownItem(Animation animation, IScreen screen)
		{
			//add this dude
			var dropitem = new AnimationDropdownItem(animation, this, screen);
			AddDropdownItem(dropitem);

			return dropitem;
		}

		private void OnContextMenu(object obj, ClickEventArgs e)
		{
			if (e.Button == MouseButton.Right)
			{
				//pop up a context menu
				var hamburger = new ContextMenu(e.Position);
				hamburger.AddItem(null, "Add Animation", OnAddAnimation);
				hamburger.AddItem(null, "Edit Animation", OnEditAnimation);
				Screen.ScreenManager.AddScreen(hamburger);
			}
			else
			{
				CreateDropdownList(obj, e);
			}
		}

		private void OnAddAnimation(object obj, ClickEventArgs e)
		{
			var msgBox = new AnimationMessageBox(null, _animationContainer);
			msgBox.OnSelect += (obj2, e2) =>
			{
				//add the animation to the container
				var cmd = new AddAnimation(_animationContainer, msgBox.AnimationName.Text, msgBox.AnimationLength.Number);
				_undoStack.Add(cmd);

				//add a control for it
				var animation = _animationContainer.FindAnimation(msgBox.AnimationName.Text);
				var dropdownItem = AddAnimationDropdownItem(animation, Screen);
				SelectedDropdownItem = dropdownItem;
			};

			Screen.ScreenManager.AddScreen(msgBox);
		}

		private void OnEditAnimation(object obj, ClickEventArgs e)
		{
			var msgBox = new AnimationMessageBox(SelectedItem, _animationContainer);
			msgBox.OnSelect += (obj2, e2) =>
			{
				//add the animation to the container
				SelectedItem.Name = msgBox.AnimationName.Text;
				SelectedItem.SetTime(msgBox.AnimationLength.Number);
				var animationDropdown = SelectedDropdownItem as AnimationDropdownItem;
				if (null != animationDropdown)
				{
					animationDropdown.AnimationName.Text = msgBox.AnimationName.Text;
				}

				SelectedDropdownItem = SelectedDropdownItem;
			};

			Screen.ScreenManager.AddScreen(msgBox);
		}
	}
}
