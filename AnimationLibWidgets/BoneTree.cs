using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using UndoRedoBuddy;

namespace AnimationLibWidgets
{
	/// <summary>
	/// This is a tree control with a skeleton structure in it
	/// </summary>
	public class BoneTree : Tree<Bone>
	{
		private bool _garmentBones;
		private AnimationContainer _animations;
		private UndoRedoStack _undoStack;
		private bool _anchorBones;

		public BoneTree(IScreen screen, bool garmentBones, AnimationContainer animations, UndoRedoStack undoStack, bool anchorBones) : base(screen)
		{
			_anchorBones = anchorBones;
			_undoStack = undoStack;
			_animations = animations;
			_garmentBones = garmentBones;
			AddData(_animations);
		}

		/// <summary>
		/// Add all the bones in an animation container to the control.
		/// </summary>
		/// <param name="container">animation container holding all the bones</param>
		private void AddData(AnimationContainer container)
		{
			if (null != container.Skeleton &&
				null != container.Skeleton.RootBone)
			{
				AddBonesToTreeControl(container.Skeleton.RootBone, null);
			}
		}

		/// <summary>
		/// add all teh child bone
		/// </summary>
		/// <param name="bone">the bone to add to the tree with all child bones</param>
		/// <param name="parent">the parent tree item to add this dude under. null if this is the root node</param>
		private void AddBonesToTreeControl(Bone bone, BoneTreeItem parent)
		{
			//If we don't want to show garment bones, this isn't the root bone, and is a garment bone, dont add to the tree
			if (!_garmentBones &&
				null != parent &&
				bone.IsGarment &&
				!bone.AddToTools)
			{
				return;
			}
			else if (!_anchorBones && bone.BoneType == EBoneType.Anchor)
			{
				return;
			}

			//create the item
			var treeItem = new BoneTreeItem(bone, this, parent, Screen, _animations, _undoStack);
			
			//add the sub items
			foreach (var child in bone.Bones)
			{
				AddBonesToTreeControl(child, treeItem);
			}

			if (null != parent)
			{
				parent.AddItem(treeItem);
			}
			else
			{
				AddItem(treeItem);
			}
		}
	}
}
