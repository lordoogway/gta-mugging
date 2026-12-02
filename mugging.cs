using System;
using System.Collections.Generic;
using System.IO;
using GTA;
using GTA.Math;
using GTA.Native;

namespace mugging
{
    public static class MugConfig
    {
        public static bool Enabled = true;

        public static float MaxRange = 12f;

        public static int CardiacChance = 5;
        public static int ComplyChance = 75;
        public static int PullGunChance = 8;

        public static int CallCopsChance = 20;
        public static int CallDelayMinMs = 20000;
        public static int CallDelayMaxMs = 20000;
        public static int PhoneMs = 4000;
        public static float CallMaxPlayerDistance = 150f;

        public static int HandsUpMs = 1800;
        public static int GiveAnimMs = 1300;
        public static int CooldownMs = 600000;
        public static int JackpotChance = 3;

        public static int BrokeMin = 0, BrokeMax = 25;
        public static int AverageMin = 20, AverageMax = 160;
        public static int WealthyMin = 150, WealthyMax = 900;
        public static int RichMin = 500, RichMax = 4500;

        public static void Load()
        {
            try
            {
                string iniPath = Path.Combine("scripts", "Mugging.ini");
                if (!File.Exists(iniPath)) return;

                ScriptSettings s = ScriptSettings.Load(iniPath);
                if (s == null) return;

                Enabled = s.GetValue<bool>("General", "Enabled", Enabled);
                MaxRange = s.GetValue<float>("General", "MaxRange", MaxRange);
                HandsUpMs = s.GetValue<int>("General", "HandsUpMs", HandsUpMs);
                GiveAnimMs = s.GetValue<int>("General", "GiveAnimMs", GiveAnimMs);
                CooldownMs = s.GetValue<int>("General", "CooldownMs", CooldownMs);
                JackpotChance = s.GetValue<int>("General", "JackpotChance", JackpotChance);

                CardiacChance = s.GetValue<int>("Outcomes", "CardiacChance", CardiacChance);
                ComplyChance = s.GetValue<int>("Outcomes", "ComplyChance", ComplyChance);
                PullGunChance = s.GetValue<int>("Outcomes", "PullGunChance", PullGunChance);

                CallCopsChance = s.GetValue<int>("Police", "CallCopsChance", CallCopsChance);
                CallDelayMinMs = s.GetValue<int>("Police", "CallDelayMinMs", CallDelayMinMs);
                CallDelayMaxMs = s.GetValue<int>("Police", "CallDelayMaxMs", CallDelayMaxMs);
                PhoneMs = s.GetValue<int>("Police", "PhoneMs", PhoneMs);
                CallMaxPlayerDistance = s.GetValue<float>("Police", "CallMaxPlayerDistance", CallMaxPlayerDistance);

                BrokeMin = s.GetValue<int>("Loot", "BrokeMin", BrokeMin);
                BrokeMax = s.GetValue<int>("Loot", "BrokeMax", BrokeMax);
                AverageMin = s.GetValue<int>("Loot", "AverageMin", AverageMin);
                AverageMax = s.GetValue<int>("Loot", "AverageMax", AverageMax);
                WealthyMin = s.GetValue<int>("Loot", "WealthyMin", WealthyMin);
                WealthyMax = s.GetValue<int>("Loot", "WealthyMax", WealthyMax);
                RichMin = s.GetValue<int>("Loot", "RichMin", RichMin);
                RichMax = s.GetValue<int>("Loot", "RichMax", RichMax);
            }
            catch (Exception ex)
            {
                MugLog.Write("Config load failed: " + ex.Message);
            }
        }
    }

    public static class MugLog
    {
        private static readonly HashSet<string> seen = new HashSet<string>();

        public static void Write(string msg)
        {
            try
            {
                if (!seen.Add(msg)) return;
                Directory.CreateDirectory("scripts");
                File.AppendAllText(
                    Path.Combine("scripts", "Mugging.log"),
                    DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine
                );
            }
            catch { }
        }
    }

    public enum Wealth { Broke, Average, Wealthy, Rich }

    public static class WealthTable
    {
        private static readonly HashSet<int> rich = new HashSet<int>();
        private static readonly HashSet<int> wealthy = new HashSet<int>();
        private static readonly HashSet<int> broke = new HashSet<int>();

        static WealthTable()
        {
            Fill(rich,
                "a_m_m_bevhills_01", "a_m_m_bevhills_02", "a_m_y_bevhills_01", "a_m_y_bevhills_02",
                "a_f_m_bevhills_01", "a_f_m_bevhills_02",
                "a_f_y_bevhills_01", "a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_bevhills_05",
                "a_m_y_vinewood_01", "a_m_y_vinewood_02", "a_m_y_vinewood_03", "a_m_y_vinewood_04",
                "a_f_y_vinewood_01", "a_f_y_vinewood_02", "a_f_y_vinewood_03", "a_f_y_vinewood_04",
                "a_m_m_malibu_01", "a_f_y_scdressy_01", "a_f_y_topless_01",
                "a_f_y_clubcust_01", "a_f_y_clubcust_02", "a_f_y_clubcust_03", "a_f_y_clubcust_04",
                "a_m_y_clubcust_01", "a_m_y_clubcust_02", "a_m_y_clubcust_03", "a_m_y_clubcust_04",
                "a_f_y_gencaspat_01", "a_f_y_smartcaspat_01", "a_m_m_gencaspat_01", "a_m_y_gencaspat_01", "a_m_y_smartcaspat_01",
                "a_f_m_ktown_01", "a_f_m_ktown_02", "a_f_o_ktown_01", "a_m_m_ktown_01", "a_m_o_ktown_01",
                "a_m_m_hasjew_01", "a_m_y_hasjew_01",
                "s_m_m_highsec_01", "s_m_m_highsec_02", "s_m_m_movprem_01", "s_f_m_fembarber"
            );

            Fill(wealthy,
                "a_m_m_business_01", "a_m_y_business_01", "a_m_y_business_02", "a_m_y_business_03",
                "a_f_m_business_02", "a_f_y_business_01", "a_f_y_business_02", "a_f_y_business_03", "a_f_y_business_04",
                "a_m_m_golfer_01", "a_m_y_golfer_01", "a_f_y_golfer_01",
                "a_f_y_tennis_01", "a_m_m_tennis_01",
                "a_m_m_tourist_01", "a_m_m_tourist_02", "a_f_m_tourist_01", "a_f_y_tourist_01", "a_f_y_tourist_02",
                "a_m_y_yoga_01", "a_f_y_yoga_01",
                "a_f_y_fitness_01", "a_f_y_fitness_02", "a_m_y_fitness_01", "a_m_y_fitness_02",
                "a_f_y_runner_01", "a_m_y_runner_01", "a_m_y_runner_02",
                "a_f_y_hipster_01", "a_f_y_hipster_02", "a_f_y_hipster_03", "a_f_y_hipster_04",
                "a_m_y_hipster_01", "a_m_y_hipster_02", "a_m_y_hipster_03",
                "a_f_y_epsilon_01", "a_m_y_epsilon_01", "a_m_y_epsilon_02",
                "a_f_y_genhot_01", "a_f_y_beach_01", "a_f_y_beach_02",
                "a_m_y_beach_01", "a_m_y_beach_02", "a_m_y_beach_03", "a_m_y_beach_04",
                "a_m_y_beachvesp_01", "a_m_y_beachvesp_02",
                "a_m_y_stwhi_01", "a_m_y_stwhi_02", "a_m_y_vindouche_01",
                "a_m_y_ktown_01", "a_m_y_ktown_02", "a_f_y_ktown_01",
                "a_m_m_paparazzi_01", "a_m_y_genstreet_01", "a_m_y_genstreet_02",
                "s_m_m_doctor_01", "s_m_m_lawyer_01", "s_m_m_scientist_01", "s_f_y_scrubs_01",
                "s_m_y_pilot_01", "s_m_m_pilot_01", "s_m_m_pilot_02", "s_f_y_airhostess_01"
            );

            Fill(broke,
                "a_m_m_tramp_01", "a_m_o_tramp_01", "a_m_m_trampbeac_01",
                "a_f_m_tramp_01", "a_f_m_trampbeac_01", "a_m_y_methhead_01",
                "a_f_m_skidrow_01", "a_m_m_skidrow_01",
                "a_f_o_genstreet_01", "a_f_o_salton_01", "a_f_m_salton_01", "a_f_y_rurmeth_01",
                "a_m_m_hillbilly_01", "a_m_m_hillbilly_02",
                "a_m_m_rurmeth_01", "a_m_m_salton_01", "a_m_m_salton_02", "a_m_m_salton_03", "a_m_m_salton_04",
                "a_m_o_acult_01", "a_m_o_acult_02", "a_m_y_acult_01", "a_m_y_acult_02",
                "a_m_o_beach_01", "a_m_o_genstreet_01", "a_m_o_salton_01",
                "a_m_y_hippy_01", "a_f_y_hippie_01",
                "a_m_y_salton_01", "a_m_y_downtown_01",
                "a_m_y_cyclist_01", "a_m_y_roadcyc_01",
                "a_m_y_skater_01", "a_m_y_skater_02", "a_f_y_skater_01",
                "a_f_m_soucent_01", "a_f_m_soucent_02", "a_f_m_soucentmc_01",
                "a_f_o_soucent_01", "a_f_o_soucent_02",
                "a_f_y_soucent_01", "a_f_y_soucent_02", "a_f_y_soucent_03",
                "a_m_m_soucent_01", "a_m_m_soucent_02", "a_m_m_soucent_03", "a_m_m_soucent_04",
                "a_m_o_soucent_01", "a_m_o_soucent_02", "a_m_o_soucent_03",
                "a_m_y_soucent_01", "a_m_y_soucent_02", "a_m_y_soucent_03", "a_m_y_soucent_04",
                "a_f_m_eastsa_01", "a_f_m_eastsa_02", "a_f_y_eastsa_01", "a_f_y_eastsa_02", "a_f_y_eastsa_03",
                "a_m_m_eastsa_01", "a_m_m_eastsa_02", "a_m_y_eastsa_01", "a_m_y_eastsa_02",
                "a_f_m_fatbla_01", "a_f_m_fatcult_01", "a_f_m_fatwhite_01",
                "a_m_m_afriamer_01", "a_m_m_fatlatin_01", "a_m_m_genfat_01", "a_m_m_genfat_02",
                "a_m_m_indian_01", "a_f_o_indian_01", "a_f_y_indian_01",
                "a_m_m_mexcntry_01", "a_m_m_mexlabor_01", "a_m_y_mexthug_01",
                "a_m_m_og_boss_01", "a_m_m_prolhost_01", "a_m_m_socenlat_01",
                "a_m_m_stlat_02", "a_m_y_stbla_01", "a_m_y_stbla_02", "a_m_y_stlat_01",
                "s_f_y_hooker_01", "s_f_y_hooker_02", "s_f_y_hooker_03",
                "s_m_y_strvend_01", "s_m_m_strvend_01", "s_m_m_strpreach_01",
                "s_m_y_garbage", "s_m_y_dockwork_01", "s_m_m_dockwork_01",
                "s_m_y_construct_01", "s_m_y_construct_02", "s_m_m_cntrybar_01"
            );
        }

        private static void Fill(HashSet<int> set, params string[] names)
        {
            foreach (string n in names) set.Add(new Model(n).Hash);
        }

        public static Wealth Of(Ped p)
        {
            int hash = p.Model.Hash;
            if (rich.Contains(hash)) return Wealth.Rich;
            if (wealthy.Contains(hash)) return Wealth.Wealthy;
            if (broke.Contains(hash)) return Wealth.Broke;

            int pedType = Function.Call<int>(GTA.Native.Hash.GET_PED_TYPE, p.Handle);
            if (pedType == 23 || pedType == 24) return Wealth.Broke;

            return Wealth.Average;
        }

        public static int RollLoot(Wealth w, Random rng)
        {
            int min, max;
            switch (w)
            {
                case Wealth.Broke: min = MugConfig.BrokeMin; max = MugConfig.BrokeMax; break;
                case Wealth.Wealthy: min = MugConfig.WealthyMin; max = MugConfig.WealthyMax; break;
                case Wealth.Rich: min = MugConfig.RichMin; max = MugConfig.RichMax; break;
                default: min = MugConfig.AverageMin; max = MugConfig.AverageMax; break;
            }
            if (max < min) max = min;
            int amount = rng.Next(min, max + 1);
            if (amount > 0 && rng.Next(100) < MugConfig.JackpotChance) amount *= 4;
            return amount;
        }
    }

    public enum Outcome { Comply, CardiacArrest, PullGun, FleeNoPay }
    public enum Stage { HandsUp, HandingOff, Fleeing, Calling, Dying }

    public class Victim
    {
        public Ped Ped;
        public Outcome Outcome;
        public Wealth Wealth;
        public Stage Stage;
        public int StageEnd;
        public bool WillCall;
        public int CallAt;
        public int Loot;
    }

    public class MugEngine
    {
        private const string GiveAnimDict = "mp_common";
        private const string GiveAnimName = "givetake1_a";

        private readonly Random rng = new Random();
        private readonly List<Victim> victims = new List<Victim>();
        private readonly Dictionary<int, int> cooldown = new Dictionary<int, int>();

        public void Update()
        {
            if (!MugConfig.Enabled) return;

            int now = Game.GameTime;
            UpdateAimTrigger(now);

            for (int i = victims.Count - 1; i >= 0; i--)
            {
                if (!UpdateVictim(victims[i], now))
                    victims.RemoveAt(i);
            }
        }

        private void UpdateAimTrigger(int now)
        {
            Ped me = Game.Player.Character;
            if (me == null || !me.Exists() || me.IsDead || me.IsInVehicle() || me.IsRagdoll
                || !Function.Call<bool>(GTA.Native.Hash.IS_PED_ARMED, me.Handle, 4))
                return;

            if (!IsPlayerAimingGun(me))
                return;

            if (!Game.IsControlJustPressed(Control.Context))
                return;

            Ped target = GetAimedPed(me);
            if (!IsMuggable(target, me, now))
                return;

            StartMugging(target, me, now);
        }

        private static bool IsPlayerAimingGun(Ped me)
        {
            return me.IsAiming
                || Function.Call<bool>(GTA.Native.Hash.IS_PLAYER_FREE_AIMING, Game.Player.Handle)
                || Game.IsControlPressed(Control.Aim);
        }

        private static Ped GetAimedPed(Ped me)
        {
            int handle = 0;

            OutputArgument arg = new OutputArgument();
            if (Function.Call<bool>(GTA.Native.Hash.GET_ENTITY_PLAYER_IS_FREE_AIMING_AT, Game.Player.Handle, arg))
            {
                handle = arg.GetResult<int>();
            }
            else
            {
                arg = new OutputArgument();
                if (Function.Call<bool>(GTA.Native.Hash.GET_PLAYER_TARGET_ENTITY, Game.Player.Handle, arg))
                    handle = arg.GetResult<int>();
            }

            if (handle != 0)
            {
                Ped direct = Entity.FromHandle(handle) as Ped;
                if (direct != null) return direct;
            }

            Vector3 camPos = GameplayCamera.Position;
            Vector3 camDir = GameplayCamera.Direction;
            float rayDist = Vector3.Distance(camPos, me.Position) + MugConfig.MaxRange + 2f;
            RaycastResult hit = World.Raycast(camPos, camPos + camDir * rayDist, IntersectFlags.Peds, me);
            if (hit.DidHit && hit.HitEntity != null)
            {
                return hit.HitEntity as Ped;
            }

            return null;
        }

        private bool IsMuggable(Ped p, Ped me, int now)
        {
            if (p == null || !p.Exists() || p.IsDead || p.IsPlayer || p == me) return false;
            if (!p.IsHuman || p.IsInVehicle() || p.IsPersistent || p.IsRagdoll) return false;

            int type = Function.Call<int>(GTA.Native.Hash.GET_PED_TYPE, p.Handle);
            if (type != 4 && type != 5 && type != 23 && type != 24) return false;

            if (me.Position.DistanceTo(p.Position) > MugConfig.MaxRange) return false;

            int expiry;
            if (cooldown.TryGetValue(p.Handle, out expiry) && expiry > now) return false;

            return true;
        }

        private Outcome RollOutcome()
        {
            int r = rng.Next(100);
            int cardiac = MugConfig.CardiacChance;
            int comply = cardiac + MugConfig.ComplyChance;
            int gun = comply + MugConfig.PullGunChance;

            if (r < cardiac) return Outcome.CardiacArrest;
            if (r < comply) return Outcome.Comply;
            if (r < gun) return Outcome.PullGun;
            return Outcome.FleeNoPay;
        }

        private void StartMugging(Ped p, Ped me, int now)
        {
            if (cooldown.Count > 200) PruneCooldowns(now);
            cooldown[p.Handle] = now + MugConfig.CooldownMs;

            Victim v = new Victim();
            v.Ped = p;
            v.Wealth = WealthTable.Of(p);
            v.Outcome = RollOutcome();
            v.Loot = WealthTable.RollLoot(v.Wealth, rng);

            p.BlockPermanentEvents = true;
            p.KeepTaskWhenMarkedAsNoLongerNeeded = true;

            switch (v.Outcome)
            {
                case Outcome.Comply:
                    v.Stage = Stage.HandsUp;
                    v.StageEnd = now + MugConfig.HandsUpMs;
                    p.Task.ClearAllImmediately();
                    p.Task.HandsUp(MugConfig.HandsUpMs + 500);
                    break;

                case Outcome.FleeNoPay:
                    p.Task.ClearAllImmediately();
                    p.Task.FleeFrom(me);
                    v.Stage = Stage.Fleeing;
                    break;

                case Outcome.CardiacArrest:
                    p.Task.ClearAllImmediately();
                    Function.Call(GTA.Native.Hash.SET_PED_TO_RAGDOLL, p.Handle, 4000, 4000, 0, false, false, false);
                    v.Stage = Stage.Dying;
                    v.StageEnd = now + 1500;
                    break;

                case Outcome.PullGun:
                    p.BlockPermanentEvents = false;
                    GiveRandomWeapon(p);
                    p.Task.ClearAllImmediately();
                    Function.Call(GTA.Native.Hash.SET_PED_COMBAT_ATTRIBUTES, p.Handle, 46, true);
                    p.Task.Combat(me);
                    return;
            }

            if (v.Outcome == Outcome.Comply || v.Outcome == Outcome.FleeNoPay)
            {
                v.WillCall = rng.Next(100) < MugConfig.CallCopsChance;
                int delay = rng.Next(MugConfig.CallDelayMinMs, Math.Max(MugConfig.CallDelayMinMs, MugConfig.CallDelayMaxMs) + 1);
                v.CallAt = now + (v.WillCall ? delay : 25000);
            }

            victims.Add(v);
        }

        private void StartHandOff(Victim v, Ped p, Ped me, int now)
        {
            if (v.Loot <= 0)
            {
                p.Task.FleeFrom(me);
                v.Stage = Stage.Fleeing;
                return;
            }

            if (me != null && me.Exists())
            {
                Function.Call(GTA.Native.Hash.TASK_TURN_PED_TO_FACE_ENTITY, p.Handle, me.Handle, 600);
            }

            Function.Call(GTA.Native.Hash.REQUEST_ANIM_DICT, GiveAnimDict);
            if (Function.Call<bool>(GTA.Native.Hash.HAS_ANIM_DICT_LOADED, GiveAnimDict))
            {
                Function.Call(
                    GTA.Native.Hash.TASK_PLAY_ANIM,
                    p.Handle,
                    GiveAnimDict,
                    GiveAnimName,
                    8.0f,
                    -8.0f,
                    MugConfig.GiveAnimMs,
                    48,
                    0.0f,
                    false,
                    false,
                    false
                );
            }

            v.Stage = Stage.HandingOff;
            v.StageEnd = now + MugConfig.GiveAnimMs;
        }

        private void GiveRandomWeapon(Ped p)
        {
            WeaponHash[] pool = { WeaponHash.Pistol, WeaponHash.CombatPistol, WeaponHash.SNSPistol, WeaponHash.Knife };
            WeaponHash pick = pool[rng.Next(pool.Length)];
            p.Weapons.Give(pick, 60, true, true);
        }

        private void PruneCooldowns(int now)
        {
            List<int> dead = new List<int>();
            foreach (KeyValuePair<int, int> kv in cooldown)
                if (kv.Value <= now) dead.Add(kv.Key);
            foreach (int k in dead) cooldown.Remove(k);
        }

        private bool UpdateVictim(Victim v, int now)
        {
            Ped p = v.Ped;
            if (p == null || !p.Exists()) return false;
            if (p.IsDead && v.Stage != Stage.Dying) return false;

            Ped me = Game.Player.Character;

            switch (v.Stage)
            {
                case Stage.HandsUp:
                    if (now >= v.StageEnd)
                    {
                        StartHandOff(v, p, me, now);
                    }
                    break;

                case Stage.HandingOff:
                    if (now >= v.StageEnd)
                    {
                        Pay(v);
                        p.Task.FleeFrom(me);
                        v.Stage = Stage.Fleeing;
                    }
                    break;

                case Stage.Fleeing:
                    if (now >= v.CallAt)
                    {
                        if (v.WillCall)
                        {
                            p.Task.UseMobilePhone(MugConfig.PhoneMs);
                            v.Stage = Stage.Calling;
                            v.StageEnd = now + MugConfig.PhoneMs;
                        }
                        else
                        {
                            ReleasePed(p);
                            return false;
                        }
                    }
                    break;

                case Stage.Calling:
                    if (now >= v.StageEnd)
                    {
                        CallCops(v, me);
                        p.Task.FleeFrom(me);
                        ReleasePed(p);
                        return false;
                    }
                    break;

                case Stage.Dying:
                    if (now >= v.StageEnd)
                    {
                        p.Kill();
                        ReleasePed(p);
                        return false;
                    }
                    break;
            }

            return true;
        }

        private static void ReleasePed(Ped p)
        {
            if (p == null || !p.Exists()) return;
            p.BlockPermanentEvents = false;
            p.KeepTaskWhenMarkedAsNoLongerNeeded = false;
            p.MarkAsNoLongerNeeded();
        }

        private void Pay(Victim v)
        {
            if (v.Loot <= 0) return;
            Game.Player.Money += v.Loot;
        }

        private void CallCops(Victim v, Ped me)
        {
            if (me == null || !me.Exists()) return;
            if (me.Position.DistanceTo(v.Ped.Position) > MugConfig.CallMaxPlayerDistance) return;

            if (Game.Player.Wanted.WantedLevel < 1)
            {
                Game.Player.Wanted.SetWantedLevel(1, false);
                Game.Player.Wanted.ApplyWantedLevelChangeNow(false);
            }
        }
    }

    public class MuggingScript : Script
    {
        private readonly MugEngine engine;

        public MuggingScript()
        {
            MugConfig.Load();
            engine = new MugEngine();
            Tick += OnTick;
            Interval = 0;
        }

        private void OnTick(object sender, EventArgs e)
        {
            try
            {
                engine.Update();
            }
            catch (Exception ex)
            {
                MugLog.Write("Update error: " + ex);
            }
        }
    }
}