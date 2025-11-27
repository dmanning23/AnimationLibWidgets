using AnimationLib;
using AnimationLib.Commands;
using InputHelper;
using MenuBuddy;
using Microsoft.Xna.Framework;
using UndoRedoBuddy;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a combobox that lists all the Joints in a bone.
	/// </summary>
	public class JointDropdown : Dropdown<Joint>
	{
		private Bone _bone;
		private AnimationContainer _animations;
		private UndoRedoStack _undoStack;

		public JointDropdown(IScreen screen, AnimationContainer animations, UndoRedoStack undoStack) : base(screen)
		{
			_animations = animations;
			_undoStack = undoStack;

			OnClick += OnContextMenu;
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

			_bone = bone;

			//clear out all the current items
			Clear();

			foreach (var joint in bone.Joints)
			{
				AddJointDropdownItem(joint);
			}
		}

		private DropdownItem<Joint> AddJointDropdownItem(Joint joint)
		{
			//add this dude
			var dropitem = new DropdownItem<Joint>(joint, this)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center,
				Size = new Vector2(350f, 48f),
				Clickable = false
			};

			var label = new Label(joint.Name, Screen.Content, FontSize.Small)
			{
				Vertical = VerticalAlignment.Center,
				Horizontal = HorizontalAlignment.Center
			};

			dropitem.AddItem(label);
			AddDropdownItem(dropitem);

			return dropitem;
		}

		private void OnContextMenu(object obj, ClickEventArgs e)
		{
			if ((null != _bone) && (e.Button == MouseButton.Right))
			{
				//pop up a context menu
				var hamburger = new ContextMenu(e.Position);
				hamburger.AddItem(null, "Add Weight Joint", OnAddWeightJoint);
				Screen.ScreenManager.AddScreen(hamburger);
			}
			else if (null != _bone)
			{
				CreateDropdownList(obj, e);
			}
		}

		private void OnAddWeightJoint(object obj, ClickEventArgs e)
		{
			var jointName = _bone.Name + " Weight";

			//add the bone to the skeleton
			var cmd = new AddJoint(_animations, jointName, _bone, true);
			_undoStack.Add(cmd);

			//create a tree item for the bone
			var joint = _bone.GetJoint(jointName);
			var jointItem = AddJointDropdownItem(joint);

			SelectedDropdownItem = jointItem;
		}
	}
}
