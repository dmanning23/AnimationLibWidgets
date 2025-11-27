using AnimationLib;
using InputHelper;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnimationLib.Commands;
using UndoRedoBuddy;

namespace AnimationLibWidgets
{
	public class BoneTreeItem : TreeItem<Bone>
	{
		public Label BoneName { get; private set; }
		private IScreen _screen;
		private AnimationContainer _animations;
		private UndoRedoStack _undoStack;

		public BoneTreeItem(Bone item, ITree<Bone> tree, BoneTreeItem parent, IScreen screen, AnimationContainer animations, UndoRedoStack undoStack) : base(item, tree, parent)
		{
			_undoStack = undoStack;
			_animations = animations;
			_screen = screen;

			BoneName = new Label(item.Name, screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Left,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.None, screen.Transition),
			};

			var layout = new RelativeLayout()
			{
				Size = new Vector2(BoneName.Rect.Width, 32),
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Left
			};
			
			layout.AddItem(BoneName);
			SetButton(layout);

			ItemButton.OnClick += PopupContextMenu;
		}

		public void PopupContextMenu(object obj, ClickEventArgs e)
		{
			if (e.Button == MouseButton.Right)
			{
				//pop up a context menu for the user to do some actions on this bone
				var hamburger = new ContextMenu(e.Position);
				hamburger.AddItem(null, "Rename", OnRename);
				hamburger.AddItem(null, "Delete", OnDelete);
				hamburger.AddItem(null, "Add Child Bone", OnAddChild);
				_screen.ScreenManager.AddScreen(hamburger);
			}
		}

		public void OnRename(object obj, ClickEventArgs e)
		{
			//get a name for the bone
			var msgBox = new BoneNameMessageBox(_animations.Skeleton, Item);
			msgBox.OnSelect += (obj2, e2) => {

				//edit the tree item for the bone
				BoneName.Text = msgBox.BoneName.Text;
			};

			_screen.ScreenManager.AddScreen(msgBox);
		}

		public void OnAddChild(object obj, ClickEventArgs e)
		{
			//get a name for the bone
			var msgBox = new BoneNameMessageBox(_animations.Skeleton, null);
			msgBox.OnSelect += (obj2, e2) => {

				//add the bone to the skeleton
				var cmd = new AddBone(_animations, msgBox.BoneName.Text, this.Item.Name);
				_undoStack.Add(cmd);

				//create a tree item for the bone
				var bone = _animations.Skeleton.GetBone(msgBox.BoneName.Text);
				var treeItem = new BoneTreeItem(bone, Tree, this, _screen, _animations, _undoStack);
				treeItem.LoadContent(_screen);
				AddItem(treeItem);
			};

			_screen.ScreenManager.AddScreen(msgBox);
		}

		public void OnDelete(object obj, ClickEventArgs e)
		{
			//var msgBox =
		}
	}
}
