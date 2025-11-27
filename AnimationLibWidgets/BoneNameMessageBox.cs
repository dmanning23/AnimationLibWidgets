using AnimationLib;
using InputHelper;
using MenuBuddy;
using Microsoft.Xna.Framework;
using System.Threading.Tasks;

namespace AnimationLibWidgets
{
	public class BoneNameMessageBox : MessageBoxScreen
	{
		readonly Skeleton _skeleton;
		readonly Bone _bone;
		public TextEdit BoneName { get; set; }

		public BoneNameMessageBox(Skeleton skeleton, Bone bone) : base("Bone name:", "")
		{
			_skeleton = skeleton;
			_bone = bone;
		}

		protected override async Task AddAdditionalControls()
		{
			await base.AddAdditionalControls();

			//add a shim between the text and the buttons
			ControlStack.AddItem(new Shim() { Size = new Vector2(0, 16f) });

			//add the edit box to change the language resource
			BoneName = new TextEdit(null != _bone ? _bone.Name : "", Content, FontSize.Small)
			{
				Size = new Vector2(768f, 32f),
				Horizontal = HorizontalAlignment.Center,
				Vertical = VerticalAlignment.Center,
				HasBackground = true
			};
			OnSelect += OnSetBoneName;

			//add the dropdown to the controlstack
			ControlStack.AddItem(BoneName);
		}

		protected override bool Validate()
		{
			if (null != _skeleton.GetBone(BoneName.Text))
			{
				var errorScreen = new OkScreen($"The bone name {BoneName.Text} is already in use.");
				ScreenManager.AddScreen(errorScreen);
				return false;
			}
			else
			{
				return true;
			}
		}

		private void OnSetBoneName(object obj, ClickEventArgs e)
		{
			if (null != _bone)
			{
				_bone.Name = BoneName.Text;
			}
		}
	}
}
