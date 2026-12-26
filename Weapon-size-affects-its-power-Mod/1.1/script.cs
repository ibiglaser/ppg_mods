using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
        }

        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
			if (e.Instance.GetComponent<BetterFirearmBehaviour>() == null && e.Instance.GetComponent<FirearmBehaviour>() != null)
			{
				e.Instance.AddComponent<BetterFirearmBehaviour>();
				Cartridge customCartridge = ModAPI.FindCartridge(e.Instance.GetComponent<FirearmBehaviour>().Cartridge.name);
				customCartridge.name = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.name +" " + UnityEngine.Random.Range(1, 99999999);
				customCartridge.Damage = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.Damage;
				customCartridge.StartSpeed = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.StartSpeed;
				customCartridge.Recoil = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.Recoil;
				customCartridge.PenetrationRandomAngleMultiplier = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.PenetrationRandomAngleMultiplier;
				customCartridge.ImpactForce = e.Instance.GetComponent<FirearmBehaviour>().Cartridge.ImpactForce;
				e.Instance.GetComponent<FirearmBehaviour>().Cartridge = customCartridge;
			}
			if (e.Instance.GetComponent<BetterMachineGunBehaviour>() == null && e.Instance.GetComponent<MachineGunBehaviour>() != null)
			{
				e.Instance.AddComponent<BetterMachineGunBehaviour>();
				Cartridge customCartridge = ModAPI.FindCartridge(e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.name);
				customCartridge.name = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.name +" " + UnityEngine.Random.Range(1, 99999999);
				customCartridge.Damage = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.Damage;
				customCartridge.StartSpeed = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.StartSpeed;
				customCartridge.Recoil = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.Recoil;
				customCartridge.PenetrationRandomAngleMultiplier = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.PenetrationRandomAngleMultiplier;
				customCartridge.ImpactForce = e.Instance.GetComponent<MachineGunBehaviour>().Cartridge.ImpactForce;
				e.Instance.GetComponent<MachineGunBehaviour>().Cartridge = customCartridge;
			}
			if (e.Instance.GetComponent<BetterBlasterBehaviour>() == null && e.Instance.GetComponent<BlasterBehaviour>() != null)
			{
				e.Instance.AddComponent<BetterBlasterBehaviour>();
			}
			if (e.Instance.GetComponent<BetterProjectileLauncherBehaviour>() == null && e.Instance.GetComponent<ProjectileLauncherBehaviour>() != null)
			{
				e.Instance.AddComponent<BetterProjectileLauncherBehaviour>();
			}
			if (e.Instance.GetComponent<BetterExplosiveBehaviour>() == null && e.Instance.GetComponent<ExplosiveBehaviour>() != null)
			{
				e.Instance.AddComponent<BetterExplosiveBehaviour>();
			}
		}
	}
	public class BetterFirearmBehaviour : MonoBehaviour
    {
		public float OgDamage;
		public float OgStartSpeed;
		public float OgRecoil;
		public float OgImpactForce;
		public float OgPenetrationRandomAngleMultiplier;
		public float Multiplayer;
		public bool first = true;
		
		public void Start()
		{
			if (first)
			{
				OgDamage = this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.Damage;
				OgStartSpeed = this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.StartSpeed;
				OgRecoil = this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.Recoil;
				OgImpactForce = this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.ImpactForce;
				OgPenetrationRandomAngleMultiplier = this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.PenetrationRandomAngleMultiplier;
				first = false;
			}
		}
		public void Update()
		{
			Multiplayer = (this.gameObject.GetComponent<Rigidbody2D>().mass / this.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass);
			this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.Damage = OgDamage * Multiplayer;
			this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.StartSpeed = OgStartSpeed * Multiplayer;
			this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.Recoil = OgRecoil * Multiplayer;
			this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.PenetrationRandomAngleMultiplier = OgPenetrationRandomAngleMultiplier;
			this.gameObject.GetComponent<FirearmBehaviour>().Cartridge.ImpactForce = OgImpactForce * Multiplayer;
		}
	}
	public class BetterExplosiveBehaviour : MonoBehaviour
	{
		public float OgShockwaveStrength;
		public float OgFragmentForce;
		public float OgRange;
		public float OgAffectVictimTemperature;
		public float Multiplayer;

		public bool first = true;

		public void Start()
		{
			if (first)
			{
				OgShockwaveStrength = this.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength;
				OgFragmentForce = this.gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce;
				OgRange = this.gameObject.GetComponent<ExplosiveBehaviour>().Range;

				OgAffectVictimTemperature = this.gameObject.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature;
				first = false;
			}
		}
		public void Update()
		{
			Multiplayer = (this.gameObject.GetComponent<Rigidbody2D>().mass / this.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass);
			this.gameObject.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = OgAffectVictimTemperature * Multiplayer;
			this.gameObject.GetComponent<ExplosiveBehaviour>().Range = OgRange * this.gameObject.transform.localScale.x;
			this.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = OgShockwaveStrength * Multiplayer;
			this.gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = OgFragmentForce * Multiplayer;
			this.gameObject.GetComponent<ExplosiveBehaviour>().Killzone.transform.localScale = 2f * this.GetScale() * this.gameObject.GetComponent<ExplosiveBehaviour>().Range * Vector3.one;
		}
		private float GetScale()
		{
			return Mathf.Abs(base.transform.lossyScale.x * base.transform.lossyScale.y);
		}
	}
	public class BetterMachineGunBehaviour : MonoBehaviour
    {
		public float OgDamage;
		public float OgStartSpeed;
		public float OgRecoil;
		public float OgImpactForce;
		public float OgPenetrationRandomAngleMultiplier;
		public float Multiplayer;
		public bool first = true;
		
		public void Start()
		{
			if (first)
			{
				OgDamage = this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.Damage;
				OgStartSpeed = this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.StartSpeed;
				OgRecoil = this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.Recoil;
				OgImpactForce = this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.ImpactForce;
				OgPenetrationRandomAngleMultiplier = this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.PenetrationRandomAngleMultiplier;
				first = false;
			}
		}
		public void Update()
		{
			Multiplayer = (this.gameObject.GetComponent<Rigidbody2D>().mass / this.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass);
			this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.Damage = OgDamage * Multiplayer;
			this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.StartSpeed = OgStartSpeed * Multiplayer;
			this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.Recoil = OgRecoil * Multiplayer;
			this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.PenetrationRandomAngleMultiplier = OgPenetrationRandomAngleMultiplier;
			this.gameObject.GetComponent<MachineGunBehaviour>().Cartridge.ImpactForce = OgImpactForce * Multiplayer;
		}
	}
	public class BetterBlasterBehaviour : MonoBehaviour
    {
		public float OgSpeed;
		public float OgDamage;
		public float OgImpactStrength;
		public float OgTemperatureTarget;
		public float OgExplosionDamage;
		public float OgRecoil;
		public float Multiplayer;
		public bool first = true;
		
		public void Start()
		{
			if (first)
			{
				OgSpeed = this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().Speed;
				OgDamage = this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().damage;
				OgImpactStrength = this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength;
				OgTemperatureTarget = this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().TemperatureTarget;
				OgExplosionDamage = this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().ExplosionDamage;
				OgRecoil = this.gameObject.GetComponent<BlasterBehaviour>().Recoil;
				first = false;
			}
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt = UnityEngine.Object.Instantiate<GameObject>(this.gameObject.GetComponent<BlasterBehaviour>().Bolt, base.transform.position*999999999f, base.transform.rotation );
		}
		public void Update()
		{
			Multiplayer = (this.gameObject.GetComponent<Rigidbody2D>().mass / this.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass);
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().Speed = OgSpeed * Multiplayer;
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().damage = OgDamage * Multiplayer;
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().ImpactStrength = OgImpactStrength * Multiplayer;
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().TemperatureTarget = OgTemperatureTarget * Multiplayer;
			this.gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().ExplosionDamage = OgExplosionDamage * Multiplayer;
			this.gameObject.GetComponent<BlasterBehaviour>().Recoil = OgRecoil * Multiplayer;
		}
	}
	public class BetterProjectileLauncherBehaviour : MonoBehaviour
    {
		public float OgprojectileLaunchStrength;
		public float Multiplayer;
		public bool first = true;
		
		public void Start()
		{
			if (first)
			{
				OgprojectileLaunchStrength = this.gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength;
				first = false;
			}
			this.gameObject.GetComponent<ProjectileLauncherBehaviour>().OnLaunch += (sender, projectile) =>
            {
				if (transform.root.transform.localScale.x < 0)
				{
					projectile.transform.localScale = new Vector3(-this.gameObject.transform.localScale.x, this.gameObject.transform.localScale.y, this.gameObject.transform.localScale.z);
				}
				else { projectile.transform.localScale = this.gameObject.transform.localScale; }
				if  (projectile.GetComponent<ExplosiveBehaviour>() && !projectile.GetComponent<BetterExplosiveBehaviour>()) { projectile.AddComponent<BetterExplosiveBehaviour>(); }
			};
		}
		public void Update()
		{
			Multiplayer = (this.gameObject.GetComponent<Rigidbody2D>().mass / this.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass);
			this.gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = OgprojectileLaunchStrength * Multiplayer;
		}
	}
}
