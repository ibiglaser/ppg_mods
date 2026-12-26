using UnityEngine;
using Utility01;
using static ExplosionCreator;

namespace Mod
{
	public class Mod
	{
		private static FirearmAttachmentType.AttachmentType Type = FirearmAttachmentType.AttachmentType.Barrel;
		private static ExplosionParameters Params = ModAPI.FindSpawnable("Explosive Rounds Attachment").Prefab.GetComponent<ExplosiveAttachmentBehaviour>().ExplosionParams;
		private static int AccuracyPercent = ModAPI.FindSpawnable("Scope Attachment").Prefab.GetComponent<ScopeAttachmentBehaviour>().AccuracyPercent;
		private static float BaseCharge = ModAPI.FindSpawnable("Capacitor Attachment").Prefab.GetComponent<BatteryAttachmentBehaviour>().BaseCharge;
		private static int FireChance = ModAPI.FindSpawnable("Incendiary Rounds Attachment").Prefab.GetComponent<IncendiaryAttachmentBehaviour>().FireChance;
		private static Vector2 Offset = Vector2.zero;
		private static DialogBox Dialog = null;
		private static GameObject Current = null;
		public static void Main()
		{
			ModAPI.OnItemSpawned += (object sender, UserSpawnEventArgs Item) =>
			{
				foreach (PhysicalBehaviour Phys in Item.Instance.GetComponentsInChildren<PhysicalBehaviour>())
				{
					ContextMenuButton Button = new ContextMenuButton("Attach", () =>
					{
						if (Phys.gameObject.GetComponent(typeof(FirearmAttachmentBehaviour)))
						{ return "Remove Attachability"; }
						return "Make This Attachable";
					}, "Makes Or Removes Objects Attachable", () =>
					{
						if (Phys.gameObject.GetComponent(typeof(FirearmAttachmentBehaviour)))
						{
							try
							{
								Phys.SendMessage("Use", SendMessageOptions.DontRequireReceiver);
								foreach (FirearmAttachmentBehaviour FirearmAttachment in Item.Instance.GetComponentsInChildren(typeof(FirearmAttachmentBehaviour)))
								{
									Object.Destroy(FirearmAttachment);
								}
								Phys.transform.SetParent(null);
							}
							catch { }
						}
						else
						{
							if (PlayerPrefs.GetInt("EveryhAttahcAds", 0) <= 0)
							{
								DialogBoxManager.Dialog("<size=120%><align=\"center\">Everything Attachable<color=\"red\"><color=\"white\">\n<size=100%><align=\"left\">" +
								Utility.GetTranslatedString("\n\nI ask you to watch the tutorial on how to use the mod, so you quickly figure it out and also support us!\nYou can also join us on the discord server and subscribe to Patreon or Boosty", "\n\nЯ прошу вас посмотреть туториал как использовать мод, так вы быстро разберетесь, а также поддержите нас!\nТакже вы можете присоединится к нам в дискорд сервер и подписаться на Patreon или Boosty"), new DialogButton[]
								{
									new DialogButton("Watch video", false, () => Utility.OpenLink("https://youtu.be/2SSd5Q6Atsc")),
									new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
									new DialogButton("Patreon and Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
									new DialogButton("Close", true, () => {PlayerPrefs.SetInt("EveryhAttahcAds", 1); GetStarted(); }) 
								});
							}
							else
							{
								Current = Phys.gameObject;
								GetStarted();
							}
						}
					});
					Phys.ContextMenuOptions.Buttons.Add(Button);
				}
			};
		}
		private static void GetStarted()
		{
			DialogBox Dialog = DialogBoxManager.Dialog("Choose Attachment Effect. This Will Only Affect While Attached.", new DialogButton[]
			{
				new DialogButton("Change Accuracy", true, () => ChangeAccuracy()),
				new DialogButton("Charged Rounds", true, () => ChargedRounds()),
				new DialogButton("Incendiary Rounds", true, () => IncendiaryRounds()),
				new DialogButton("Explosive Rounds", true, () => ExplosiveRounds()),
				new DialogButton("Cancel", true)
			});
		}
		private static void ChangeAccuracy()
		{
			Dialog = DialogBoxManager.TextEntry("Enter Accuracy Modifier \nDefault = " + ModAPI.FindSpawnable("Scope Attachment").Prefab.GetComponent<ScopeAttachmentBehaviour>().AccuracyPercent + "%", "Integer Numbers Only (0 - 100)", new DialogButton[]
			{
				new DialogButton("Apply", true, () =>
				{
					try
					{
						AccuracyPercent = Mathf.Clamp(int.Parse(Dialog.EnteredText), 0, 100);
						ScopeAttachmentBehaviour ScopeAttachmentBehaviour = Current.AddComponent<ScopeAttachmentBehaviour>();
						ScopeAttachmentBehaviour.AttachmentType = Type;
						ScopeAttachmentBehaviour.AccuracyPercent = AccuracyPercent;
						ScopeAttachmentBehaviour.AttachmentOffset = Offset;
					}
					catch
					{
						string OldNumbers = Dialog.EnteredText;
						ModAPI.Notify("<color=#FF002A>Incorrect Value");
						ChangeAccuracy();
						Dialog.EnteredText = OldNumbers;
					}
				}),
				new DialogButton("Open Settings", true, () => ChooseTypeAndOffset(0)),
				new DialogButton("Go Back", true, () => GetStarted()),
			});
		}
		private static void ChargedRounds()
		{
			Dialog = DialogBoxManager.TextEntry("Enter Base Charge \ndefault = " + ModAPI.FindSpawnable("Capacitor Attachment").Prefab.GetComponent<BatteryAttachmentBehaviour>().BaseCharge, "Only Numbers", new DialogButton[]
			{
				new DialogButton("Apply", true, () =>
				{
					try
					{
						BaseCharge = Mathf.Clamp(float.Parse(Dialog.EnteredText), 0, float.MaxValue);
						BatteryAttachmentBehaviour BatteryAttachmentBehaviour = Current.AddComponent<BatteryAttachmentBehaviour>();
						BatteryAttachmentBehaviour.AttachmentType = Type;
						BatteryAttachmentBehaviour.BaseCharge = BaseCharge;
						BatteryAttachmentBehaviour.AttachmentOffset = Offset;
					}
					catch
					{
						string OldNumbers = Dialog.EnteredText;
						ModAPI.Notify("<color=#FF002A>Incorrect Value");
						ChargedRounds();
						Dialog.EnteredText = OldNumbers;
					}
				}),
				new DialogButton("Open Settings", true, () => ChooseTypeAndOffset(1)),
				new DialogButton("Go Back", true, () => GetStarted()),
			});
		}
		private static void IncendiaryRounds()
		{
			Dialog = DialogBoxManager.TextEntry("Enter Fire Chance \ndefault = " + ModAPI.FindSpawnable("Incendiary Rounds Attachment").Prefab.GetComponent<IncendiaryAttachmentBehaviour>().FireChance + "%", "Integer Numbers Only (0 - 100)", new DialogButton[]
			{
				new DialogButton("Apply", true, () =>
				{
					try
					{
						FireChance = Mathf.Clamp(int.Parse(Dialog.EnteredText), 0, 100);
						IncendiaryAttachmentBehaviour IncendiaryAttachmentBehaviour = Current.AddComponent<IncendiaryAttachmentBehaviour>();
						IncendiaryAttachmentBehaviour.AttachmentType = Type;
						IncendiaryAttachmentBehaviour.FireChance = FireChance;
						IncendiaryAttachmentBehaviour.AttachmentOffset = Offset;
					}
					catch
					{
						string OldNumbers = Dialog.EnteredText;
						ModAPI.Notify("<color=#FF002A>Incorrect Value");
						IncendiaryRounds();
						Dialog.EnteredText = OldNumbers;
					}
				}),
				new DialogButton("Open Settings", true, () => ChooseTypeAndOffset(2)),
				new DialogButton("Go Back", true, () => GetStarted()),
			});
		}
		private static void ExplosiveRounds()
		{
			Dialog = DialogBoxManager.Dialog("Apply / Open Explosion Stats Settings", new DialogButton[]
			{
				new DialogButton("Apply Exp. Stats", true, () =>
				{
					try
					{
						ExplosiveAttachmentBehaviour ExplosiveAttachmentBehaviour = Current.AddComponent<ExplosiveAttachmentBehaviour>();
						ExplosiveAttachmentBehaviour.AttachmentType = Type;
						ExplosiveAttachmentBehaviour.ExplosionParams = Params;
						ExplosiveAttachmentBehaviour.AttachmentOffset = Offset;
					}
					catch
					{
						string OldNumbers = Dialog.EnteredText;
						ModAPI.Notify("<color=#FF002A>Incorrect Value");
						ExplosiveRounds();
						Dialog.EnteredText = OldNumbers;
					}
				}),
				new DialogButton("Edit Exp. Stats", true, () => EditMostExplosiveShit()),
				new DialogButton("Open Settings", true, () => ChooseTypeAndOffset(3)),
				new DialogButton("Go Back", true, () => GetStarted()),
			});
		}
		private static void EditMostExplosiveShit()
		{
			Dialog = DialogBoxManager.Dialog("Edit Bullet Impact Explosion Stats / Settings\nBe Very Careful Large Values Can Cause Problems Such As Lags, Bugs, Game Crash, Long Game Freezes", new DialogButton[]
			{
				new DialogButton("Switch effects", false, () =>
				{
					Params.CreateParticlesAndSound = !Params.CreateParticlesAndSound;
					if (Params.CreateParticlesAndSound) ModAPI.Notify("Explosion Particles enabled");
					else ModAPI.Notify("Explosion Particles disabled");
				}),
				new DialogButton("Explosion Size", false, () =>
				{
					if (Params.EffectSize == EffectSize.Medium)
					{ Params.EffectSize = EffectSize.Large; ModAPI.Notify("Explosion Size Now Big"); }
					else if (Params.EffectSize == EffectSize.Large)
					{ Params.EffectSize = EffectSize.Small; ModAPI.Notify("Explosion Size Now Small"); }
					else
					{ Params.EffectSize = EffectSize.Medium; ModAPI.Notify("Explosion Size Now Medium");}
				}),
				new DialogButton("Explosion Range", true, () =>
				{
					Dialog = DialogBoxManager.TextEntry("Set Explosion Range \ndefault = "+ModAPI.FindSpawnable("Explosive Rounds Attachment").Prefab.GetComponent<ExplosiveAttachmentBehaviour>().ExplosionParams.Range, "Only Numbers", new DialogButton[]
					{
						new DialogButton("Apply", true, () =>
						{
							try
							{
								Params.Range = float.Parse(Dialog.EnteredText);
							}
							catch
							{
								ModAPI.Notify("<color=#FF002A>Incorrect Value");
							}
							EditMostExplosiveShit();
						}),
						new DialogButton("Go Back", true, () => EditMostExplosiveShit())
					});
				}),
				new DialogButton("Explosion Force", true, () =>
				{
					Dialog = DialogBoxManager.TextEntry("Set Explosion Force \ndefault = "+ModAPI.FindSpawnable("Explosive Rounds Attachment").Prefab.GetComponent<ExplosiveAttachmentBehaviour>().ExplosionParams.FragmentForce, "Only Numbers", new DialogButton[]
					{
						new DialogButton("Apply", true, () =>
						{
							try
							{
								Params.FragmentForce = float.Parse(Dialog.EnteredText);
							}
							catch
							{
								ModAPI.Notify("<color=#FF002A>Incorrect Value");
							}
							EditMostExplosiveShit();
						}),
						new DialogButton("Go Back", true, () => EditMostExplosiveShit())
					});
				}),
				new DialogButton("Explosion Dismember Chance", true, () =>
				{
					Dialog = DialogBoxManager.TextEntry("Set Explosion Dismember Chance \ndefault = "+ModAPI.FindSpawnable("Explosive Rounds Attachment").Prefab.GetComponent<ExplosiveAttachmentBehaviour>().ExplosionParams.DismemberChance*100+"%", "Only Numbers (0 - 100)", new DialogButton[]
					{
						new DialogButton("Apply", true, () =>
						{
							Params.DismemberChance = float.Parse(Dialog.EnteredText)*0.01f;
							EditMostExplosiveShit();
						}),
						new DialogButton("Go Back", true, () => EditMostExplosiveShit())
					});
				}),
				new DialogButton("Explosion Shrapnel Count", true, () =>
				{
					Dialog = DialogBoxManager.TextEntry("Set Explosion Shrapnel Count \ndefault = "+ModAPI.FindSpawnable("Explosive Rounds Attachment").Prefab.GetComponent<ExplosiveAttachmentBehaviour>().ExplosionParams.BallisticShrapnelCount, "Integer Numbers Only => example: 24", new DialogButton[]
					{
						new DialogButton("Apply", true, () =>
						{
							Params.BallisticShrapnelCount = int.Parse(Dialog.EnteredText);
							EditMostExplosiveShit();
						}),
						new DialogButton("Go Back", true, () => ExplosiveRounds()),
					});
				}),
				new DialogButton("Go Back", true, () => ExplosiveRounds()),
			});
		}
		private static void ChooseTypeAndOffset(int Shit)
		{
			DialogBoxManager.Dialog("Choose Attachment Type / Set Offset", new DialogButton[]
			{
				new DialogButton("Scope", true, () =>
				{
					Type = FirearmAttachmentType.AttachmentType.Scope;
					EndShit(Shit);
				}),
				new DialogButton("Barrel", true, () =>
				{
					Type = FirearmAttachmentType.AttachmentType.Barrel;
					EndShit(Shit);
				}),
				new DialogButton("Set Offset", true, () =>
				{
					Dialog = DialogBoxManager.TextEntry("Set Offset\nNumber, Number => X-Offset, Y-Offset", $"Example: {Offset.x}, {Offset.y}", new DialogButton[]
					{
						new DialogButton("Apply", true, () =>
						{
							string[] Text = Dialog.EnteredText.Split(',');
							if(Text.Length == 2)
							{
								Offset = new Vector2(float.Parse(Text[0]), float.Parse(Text[1]));
								ModAPI.Notify($"Offset Now Is {Offset}");
							}
							else
							{
								ModAPI.Notify("<color=#FF002A>Incorrect Values");
							}
							EndShit(Shit);
						}),
						new DialogButton("Go Back", true, () =>
						{
							ChooseTypeAndOffset(Shit);
						}),
					});
				}),
				new DialogButton("Go Back", true, () => EndShit(Shit))
			});
		}
		private static void EndShit(int Shit)
		{
			switch (Shit)
			{
				case 0:
					ChangeAccuracy();
					break;
				case 1:
					ChargedRounds();
					break;
				case 2:
					IncendiaryRounds();
					break;
				case 3:
					ExplosiveRounds();
					break;
			}
		}
	}
}
