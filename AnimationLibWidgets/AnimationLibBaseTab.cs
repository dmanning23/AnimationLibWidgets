using AnimationLib;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using UndoRedoBuddy;
using WidgetLib;

namespace AnimationLibWidgets
{
	public abstract class AnimationLibBaseTab : BaseTab
	{
		#region Fields

		protected Label _boneLabel;

		protected BoneTree _bones;
		protected JointDropdown _joints;
		protected ImageDropdown _images;
		protected PhysicsDropdown _physics;
		protected AnimationDropdown _animations;

		#endregion //Fields

		#region Methods

		public AnimationLibBaseTab(string tabName) : base(tabName)
		{
		}

		protected AnimationContainerDropdown AddAnimationContainerDropdown(AnimationContainer mainContainer, List<Garment> garments, AnimationContainer selectedContainer, IStackLayout layout)
		{
			//Add the dropdown with all the animation containers in it
			var dropdown = new AnimationContainerDropdown(this)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				Size = new Vector2(360f, 32f),
				HasOutline = true,
				HasBackground = true,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
			};
			dropdown.AddData(mainContainer);

			foreach (var garment in garments)
			{
				dropdown.AddData(garment);
			}
			dropdown.SelectedItem = selectedContainer;

			layout.AddItem(dropdown);
			AddShim(layout);

			return dropdown;
		}

		protected void AddBoneTree(bool garmentBones, AnimationContainer animations, UndoRedoStack undoStack, IStackLayout layout, float height, bool anchorBones)
		{
			layout.AddItem(new Label("Current Bone: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			_boneLabel = new Label("", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			};
			layout.AddItem(_boneLabel);
			AddShim(layout);

			_bones = new BoneTree(this, garmentBones, animations, undoStack, anchorBones)
			{
				Size = new Vector2(360f, height),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true,
			};

			layout.AddItem(_bones);
			AddShim(layout);
		}

		protected JointDropdown AddJointDropdown(AnimationContainer animations, UndoRedoStack undoStack, IStackLayout layout)
		{
			layout.AddItem(new Label("Joints: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			var joints = new JointDropdown(this, animations, undoStack)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			layout.AddItem(joints);
			AddShim(layout);

			return joints;
		}

		protected BoneDropdown AddBoneDropdown(AnimationContainer animations, IStackLayout layout, bool addNull = false, Bone bone = null, bool addGarmentBones = false)
		{
			layout.AddItem(new Label("Bones: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			var bones = new BoneDropdown(this, addNull, addGarmentBones)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			if (null != animations)
			{
				bones.AddData(animations);
			}
			if (null != bone)
			{
				bones.SelectedItem = bone;
			}
			layout.AddItem(bones);
			AddShim(layout);

			return bones;
		}

		protected BoneTypeDropdown AddBoneTypeDropdown(IStackLayout layout)
		{
			layout.AddItem(new Label("Bone Type: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			var boneTypes = new BoneTypeDropdown(this)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			layout.AddItem(boneTypes);
			AddShim(layout);

			return boneTypes;
		}

		protected ITextEdit AddParentBoneName(GarmentBone bone, IStackLayout layout)
		{
			layout.AddItem(new Label("Parent Bone: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			var parentBone = new TextEdit(bone.ParentBone.Name, Content)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			layout.AddItem(parentBone);
			AddShim(layout);

			return parentBone;
		}

		protected ImageDropdown AddImageDropdown(IStackLayout layout)
		{
			layout.AddItem(new Label("Images: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			_images = new ImageDropdown(this)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			layout.AddItem(_images);
			AddShim(layout);

			return _images;
		}

		protected PhysicsDropdown AddPhysicsDropdown(IStackLayout layout)
		{
			layout.AddItem(new Label("Collidables: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			_physics = new PhysicsDropdown(this)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			layout.AddItem(_physics);
			AddShim(layout);

			return _physics;
		}

		protected AnimationDropdown AddAnimationDropdown(AnimationContainer animations, UndoRedoStack undoStack, IStackLayout layout)
		{
			layout.AddItem(new Label("Animations: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			_animations = new AnimationDropdown(this, undoStack)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			_animations.AddData(animations, this);
			_animations.SelectedItem = animations.CurrentAnimation;
			layout.AddItem(_animations);
			AddShim(layout);

			return _animations;
		}

		protected AnimationPlaybackDropdown AddPlaybackTypeDropdown(EPlayback initial, IStackLayout layout)
		{
			layout.AddItem(new Label("Playback Type: ", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				Highlightable = false
			});
			var playback = new AnimationPlaybackDropdown(this)
			{
				Size = new Vector2(360f, 32f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Top,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				HasOutline = true
			};
			playback.SelectedItem = initial;
			layout.AddItem(playback);
			AddShim(layout);

			return playback;
		}

		protected void FindSelectedBone(Bone selectedBone)
		{
			if (null != selectedBone && null != _bones)
			{
				if (_bones.DisplayItem(selectedBone))
				{
					_bones.SelectedItem = selectedBone;
				}
			}
		}

		protected ICheckbox AddCheckbox(string labelText, bool initial, IStackLayout layout)
		{
			var checkboxLayout = new StackLayout(StackAlignment.Left)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
			};
			checkboxLayout.AddItem(new Label(labelText, Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
				Highlightable = false,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
			});
			var checkbox = new Checkbox(false)
			{
				Size = new Vector2(16f, 16f),
				Horizontal = HorizontalAlignment.Left,
				Vertical = VerticalAlignment.Center,
				Highlightable = true,
				TransitionObject = new WipeTransitionObject(TransitionWipeType.PopRight),
				IsChecked = initial
			};
			checkboxLayout.AddItem(checkbox);

			layout.AddItem(checkboxLayout);

			AddShim(layout);

			return checkbox;
		}

		#endregion //Methods
	}
}
