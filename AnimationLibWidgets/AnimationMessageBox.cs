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
	public class AnimationMessageBox : MessageBoxScreen
	{
		readonly Animation _animation;
		readonly AnimationContainer _animationContainer;

		public ILabel AnimationName { get; set; }

		public NumEdit AnimationLength { get; set; }

		public AnimationMessageBox(Animation animation, AnimationContainer animationContainer) : base("Edit Animation", "")
		{
			_animation = animation;
			_animationContainer = animationContainer;
		}

		protected override async Task AddAdditionalControls()
		{
			await base.AddAdditionalControls();

			//add a shim between the text and the buttons
			ControlStack.AddItem(new Shim() { Size = new Vector2(0, 16f) });

			//add the edit box to change the language resource
			ControlStack.AddItem(new Label("Animation Name:", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
			});
			AnimationName = new TextEdit(null != _animation ? _animation.Name : "", Content, FontSize.Small)
			{
				Size = new Vector2(768f, 32f),
				Horizontal = HorizontalAlignment.Center,
				Vertical = VerticalAlignment.Center,
				HasBackground = true
			};
			ControlStack.AddItem(AnimationName);

			ControlStack.AddItem(new Shim() { Size = new Vector2(0, 16f) });

			ControlStack.AddItem(new Label("Animation Length:", Content, FontSize.Small)
			{
				Horizontal = HorizontalAlignment.Left,
			});
			AnimationLength = new NumEdit(null != _animation ? _animation.Length : 0f, Content, FontSize.Small)
			{
				Size = new Vector2(768f, 32f),
				Horizontal = HorizontalAlignment.Center,
				Vertical = VerticalAlignment.Center,
				HasBackground = true
			};
			ControlStack.AddItem(AnimationLength);
		}

		protected override bool Validate()
		{
			//check if the animation name is unique
			var animation = _animationContainer.FindAnimation(AnimationName.Text);
			if ((null == _animation && null != animation) ||
				(null != _animation && null != animation && _animation != animation))
			{
				var errorScreen = new OkScreen($"The animation container {_animationContainer.Name} already contains an animation with the name {AnimationName.Text}.");
				ScreenManager.AddScreen(errorScreen);
				return false;
			}

			//check if the length is valid
			if (0f >= AnimationLength.Number)
			{
				
				var errorScreen = new OkScreen($"The animation length must be greater than 0.0");
				ScreenManager.AddScreen(errorScreen);
				return false;
			}

			return true;
		}
	}
}
