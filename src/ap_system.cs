namespace Fahrenheit.Mods.NewDawn;

[StructLayout(LayoutKind.Explicit, Size = 0x80)]
public struct DamageBufferStatus
{

    [FieldOffset(0x30)] public byte chain_count;
    [FieldOffset(0x31)] public byte back_attack;
    [FieldOffset(0x34)] public uint chr_inflicted_statuses;

    [FieldOffset(0x50)] public uint chr_unknown1_statuses;

    [FieldOffset(0x74)] public int damage_hp;
    [FieldOffset(0x78)] public int damage_mp;
    [FieldOffset(0x7C)] public int damage_atb;
}

[FhLoad(FhGameId.FFX2)]
public partial class APSystemModule : FhModule {

    public const int MP_ALTERATION_CURSE = 5;

    #region State
    public static bool y_mp_booster;
    public static bool r_mp_booster;
    public static bool p_mp_booster;
    public static bool y_mp_rage;
    public static bool r_mp_rage;
    public static bool p_mp_rage;

    public static bool y_physicist;
    public static bool r_physicist;
    public static bool p_physicist;

    public static bool y_celestial;
    public static bool r_celestial;
    public static bool p_celestial;

    private class APSystemState
    {
        public bool y_mp_booster { get; set; }
        public bool r_mp_booster { get; set; }
        public bool p_mp_booster { get; set; }
        public bool y_mp_rage { get; set; }
        public bool r_mp_rage { get; set; }
        public bool p_mp_rage { get; set; }

        public bool y_physicist { get; set; }
        public bool r_physicist { get; set; }
        public bool p_physicist { get; set; }

        public bool y_celestial { get; set; }
        public bool r_celestial { get; set; }
        public bool p_celestial { get; set; }

        public APSystemState()
        {
            y_mp_booster = APSystemModule.y_mp_booster;
            r_mp_booster = APSystemModule.r_mp_booster;
            p_mp_booster = APSystemModule.p_mp_booster;

            y_mp_rage = APSystemModule.y_mp_rage;
            r_mp_rage = APSystemModule.r_mp_rage;
            p_mp_rage = APSystemModule.p_mp_rage;

            y_physicist = APSystemModule.y_physicist;
            r_physicist = APSystemModule.r_physicist;
            p_physicist = APSystemModule.p_physicist;

            y_celestial = APSystemModule.y_celestial;
            r_celestial = APSystemModule.r_celestial;
            p_celestial = APSystemModule.p_celestial;

        }

    }

    //State helpers
    public bool HasMPRage(uint chr_id) => chr_id switch
    {
        0 => y_mp_rage,
        1 => r_mp_rage,
        2 => p_mp_rage,
        _ => false,
    };

    public bool HasMPBooster(uint chr_id) => chr_id switch
    {
        0 => y_mp_booster,
        1 => r_mp_booster,
        2 => p_mp_booster,
        _ => false,
    };

    public bool HasPhysicist(uint chr_id) => chr_id switch
    {
        0 => y_physicist,
        1 => r_physicist,
        2 => y_physicist,
        _ => false,
    };

    public bool HasCelestial(uint chr_id) => chr_id switch
    {
        0 => y_celestial,
        1 => r_celestial,
        2 => y_celestial,
        _ => false,
    };
    #endregion State

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int MsGetComData(uint arg1, byte* arg2);
    private static FhMethodHandle<MsGetComData> _MsGetComData =>
        new(new FhMethodLocation("FFX-2.exe", 0x225130));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_MsSetRamChrAbility(uint chr_id, ChrRam* ram);
    public static FhMethodHandle<d_MsSetRamChrAbility> MsSetRamChrAbility =>
        new(new FhMethodLocation("FFX-2.exe", 0x226a20));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_kySetSkill(uint chr_id, uint arg2, uint ability_id, uint arg4);
    public static FhMethodHandle<d_kySetSkill> kySetSkill =>
        new(new FhMethodLocation("FFX-2.exe", 0x1EC940));

    /* 7100228500 - Called by MsCalcHitSignal - one way the game uses this is to increase a Chr's 0xEC2 flag - increases on hits
     * Not chain count, that's a different field.
     */
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_FUN_6420C0(byte chr_id, Chr* chr, int chr_id2, Chr* chr2, uint com_id, uint cmd_addr, int param_7, DamageBufferStatus* dmg_info, uint param_9, int param_10, uint param_11);
    public static FhMethodHandle<d_FUN_6420C0> FUN_6420C0
        => new(new FhMethodLocation("FFX-2.exe", 0x242090));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte d_TOBtlOpenFukidashiWinStealItem(uint user_id, byte param_2, uint item, uint steal_result_code);
    public static FhMethodHandle<d_TOBtlOpenFukidashiWinStealItem> TOBtlOpenFukidashiWinStealItem
        => new(new FhMethodLocation("FFX-2.exe", 0x35C040));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte d_TOBtlOpenFukidashiWinStealGil(uint user_id, byte param_2, uint gil_stolen);
    public static FhMethodHandle<d_TOBtlOpenFukidashiWinStealGil> TOBtlOpenFukidashiWinStealGil
        => new(new FhMethodLocation("FFX-2.exe", 0x35BF90));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_MsUseChrMP(uint chr_id, uint cmd_id, int amount);
    public static FhMethodHandle<d_MsUseChrMP> MsUseChrMP
        => new(new FhMethodLocation("FFx-2.exe", 0x21b8a0));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate PlySave* d_MsGetSavePlayerPtr(uint chr_id);
    public static FhMethodHandle<d_MsGetSavePlayerPtr> MsGetSavePlayerPtr
        => new(new FhMethodLocation("FFX-2.exe", 0x20CC10));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_MsGetCommandMP(uint chr_id, uint cmd_id);
    public static FhMethodHandle<d_MsGetCommandMP> MsGetCommandMP
        => new(new FhMethodLocation("FFX-2.exe", 0x21acd0));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_MsCheckUseCommand(uint chr_id, uint com_id, int param_3, uint param_4);
    public static FhMethodHandle<d_MsCheckUseCommand> MsCheckUseCommand
        => new(new FhMethodLocation("FFX-2.exe", 0x21a840));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_FUN_002428E0(uint user_id, Chr* chr_user, int target_id, Chr* chr_target, DamageBufferStatus* damage_buffer_status, int param_6, uint cmd_id, byte param_8, uint param_9, uint param_10);
    public static FhMethodHandle<d_FUN_002428E0> FUN_002428E0
        => new(new FhMethodLocation("FFX-2.exe", 0x2428e0));

    public APSystemModule() { }

    /// <summary>
    ///     Main helper MP restoration function.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="amount">Negative values for 'amount' heal, positive values damage MP.</param>
    public unsafe void APRestoreMP(uint chr_id, int amount)
    {

        // Create DamageBuffer and pointer
        DamageBuffer buffer = new();
        DamageBuffer* dBuffer = &buffer;

        // assign values
        buffer.com_id = 0xff;
        buffer.target_stat = 0x02;
        buffer.chr_id = (byte)chr_id;
        buffer.damage_mp = amount;

        // Ragnarok/MP Booster auto-ability alters the amount
        if (chr_id == 0 && y_mp_booster)
        {
            buffer.damage_mp = amount - 1;
        }
        if (chr_id == 1 && r_mp_booster)
        {
            buffer.damage_mp = amount - 1;
        }
        if (chr_id == 2 && p_mp_booster)
        {
            buffer.damage_mp = amount - 1;
        }

        // execute the DamageBuffer
        FFX2.FhCall.MsDamageBufferExe.fnptr!(chr_id, chr_id, dBuffer);
    }

    /// <summary>
    ///     Prevent MP restoration when Cursed.
    /// </summary>
    public unsafe int h_FUN_002428E0(uint user_id, Chr* chr_user, int target_id, Chr* chr_target, DamageBufferStatus* damage_buffer_status, int param_6, uint com_id, byte param_8, uint param_9, uint param_10)
    {

        uint tgt_addr = (uint)chr_target;
        uint tgt_status_map = *(uint*)(tgt_addr + 0x434);

        if ( (((tgt_status_map >> 8) & 1) == 1) && damage_buffer_status->damage_mp < 0) { damage_buffer_status->damage_mp = 0; } // Curse prevents MP restoration

        return FUN_002428E0.chain_from(h_FUN_002428E0).fnptr!(user_id, chr_user, target_id, chr_target, damage_buffer_status, param_6, com_id, param_8, param_9, param_10);
    }

    /// <summary>
    ///     When Dressphere growth alogrithms are read, force base max MP to be 10.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="chr_level"></param>
    /// <param name="job_id"></param>
    /// <param name="param_4"></param>
    /// <param name="ptr_stats"></param>
    /// <returns></returns>
    public unsafe uint h_CalculateStats(uint chr_id, int chr_level, uint job_id, PlySave* param_4, int* ptr_stats) {
        uint original_result = FFX2.FhCall.CalculateStats.chain_from(h_CalculateStats).fnptr!(chr_id, chr_level, job_id, param_4, ptr_stats);
        ptr_stats[1] = 10; // force Max Base MP to be 10.
        return original_result;
    }

    /// <summary>
    ///     Read character auto-abilities and set Local State flags.
    ///     On battle start, force character's current MP to be 3. (Only for player characters)
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="ram"></param>
    public unsafe void h_MsSetRamChrAbility(uint chr_id, ChrRam* ram)
    {
        MsSetRamChrAbility.chain_from(h_MsSetRamChrAbility).fnptr!(chr_id, ram);

        Chr* ptr_chr = FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        uint chr_addr = (uint)ptr_chr;

        // set Local State flags to false and set current MP to 3.
        if (chr_id == 0)
        {
            y_mp_booster = false;
            y_mp_rage = false;
            y_physicist = false;
            y_celestial = false;

            *(uint*)(chr_addr + 0x3b8) = 3; // Starting MP is 3
        }
        if (chr_id == 1)
        {
            r_mp_booster = false;
            r_mp_rage = false;
            r_physicist = false;
            r_celestial = false;

            *(uint*)(chr_addr + 0x3b8) = 3; // Starting MP is 3
        }
        if (chr_id == 2)
        {
            p_mp_booster = false;
            p_mp_rage = false;
            p_physicist = false;
            p_celestial = false;

            *(uint*)(chr_addr + 0x3b8) = 3; // Starting MP is 3
        }

        // cycle over auto-abilities list
        ushort* ptr_a_ability_list = FhUtil.ptr_at<ushort>(0x9F8278);
        for (int i = 0; i < 32; i++)
        {
            ushort a_ability = ptr_a_ability_list[i]; // candidate

            // MP Booster / Ragnarok
            if (a_ability == 0x8071)
            {
                switch (chr_id)
                {
                    case 0:
                        y_mp_booster = true;
                        break;
                    case 1:
                        r_mp_booster = true;
                        break;
                    case 2:
                        p_mp_booster = true;
                        break;
                }
            }

            // MP Rage / Cat Nip
            if (a_ability == 0x807A)
            {
                switch (chr_id)
                {
                    case 0:
                        y_mp_rage = true;
                        *(uint*)(chr_addr + 0x3b8) = 5; // Starting MP is now 5
                        break;
                    case 1:
                        r_mp_rage = true;
                        *(uint*)(chr_addr + 0x3b8) = 5; // Starting MP is now 5
                        break;
                    case 2:
                        p_mp_rage = true;
                        *(uint*)(chr_addr + 0x3b8) = 5; // Starting MP is now 5
                        break;
                }
            }

            // Physicist
            if (a_ability == 0x8008)
            {
                switch (chr_id)
                {
                    case 0:
                        y_physicist = true;
                        break;
                    case 1:
                        r_physicist = true;
                        break;
                    case 2:
                        p_physicist = true;
                        break;
                }
            }

            // Celestial
            if (a_ability == 0x8048)
            {
                switch (chr_id)
                {
                    case 0:
                        y_celestial = true;
                        break;
                    case 1:
                        r_celestial = true;
                        break;
                    case 2:
                        p_celestial = true;
                        break;
                }
            }
        }
    }

    /// <summary>
    ///     Set Local State flag on spherechange - handle Garment Grid gate activation.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="arg2"></param>
    /// <param name="ability_id"></param>
    /// <param name="arg4"></param>
    /// <returns></returns>
    public uint h_kySetSkill(uint chr_id, uint arg2, uint ability_id, uint arg4)
    {
        uint original_result = kySetSkill.chain_from(h_kySetSkill).fnptr!(chr_id, arg2, ability_id, arg4);

        // MP Booster
        if (ability_id == 0x8071)
        {
            switch (chr_id)
            {
                case 0:
                    y_mp_booster = true;
                    break;
                case 1:
                    r_mp_booster = true;
                    break;
                case 2:
                    p_mp_booster = true;
                    break;
            }
        }

        // MP Rage
        if (ability_id == 0x807A)
        {
            switch (chr_id)
            {
                case 0:
                    y_mp_rage = true;
                    break;
                case 1:
                    r_mp_rage = true;
                    break;
                case 2:
                    p_mp_rage = true;
                    break;
            }
        }

        // Physicist
        if (ability_id == 0x8008)
        {
            switch (chr_id)
            {
                case 0:
                    y_physicist = true;
                    break;
                case 1:
                    r_physicist = true;
                    break;
                case 2:
                    p_physicist = true;
                    break;
            }
        }

        // Celestial
        if (ability_id == 0x8048)
        {
            switch (chr_id)
            {
                case 0:
                    y_celestial = true;
                    break;
                case 1:
                    r_celestial = true;
                    break;
                case 2:
                    p_celestial = true;
                    break;
            }
        }

        return original_result;

    }

    /// <summary>
    ///     Restore 1 MP on turn start.
    /// </summary>
    /// <param name="chr_id"></param>
    public unsafe void h_TOBtlSetATBChr(byte chr_id)
    {
        FFX2.FhCall.TOBtlSetATBChr.chain_from(h_TOBtlSetATBChr).fnptr!(chr_id);

        uint y_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(0);
        uint r_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(1);
        uint p_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(2);
        bool y_dancing = *(byte*)(y_addr + 0x669) == 1;
        bool r_dancing = *(byte*)(r_addr + 0x669) == 1;
        bool p_dancing = *(byte*)(p_addr + 0x669) == 1;

        uint chr_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(chr_id);

        ushort com_last_used = *(ushort*)(chr_addr + 0x870);

        // Restore MP to character on turn start - Yuna Freelancer (Leblanc gets 1/4 max MP)
        ushort current_dressphere = *(ushort*)(chr_addr + 0x86a);
        if (chr_id == 0 && current_dressphere == 0x5020)
        {
            uint leblanc_restore_amount = *(uint*)(y_addr + 0x388) / 4;
            APRestoreMP(chr_id, (int)-leblanc_restore_amount);
        }
        else
        {
            // Rikku Mascot gets 2 MP on turn start
            if (chr_id == 1 && current_dressphere == 0x501A)
            {
                APRestoreMP(chr_id, -2);
            }
            // Don't restore MP if Time Trip was used - that command refills MP.
            // Or Teleport so it can't be spammed to regain MP.
            else if (com_last_used != 0x31ea && com_last_used != 0x31ee)
            {
                APRestoreMP(chr_id, -1); // default case
            }

        }


        // If character is dancing when a player character has turn / can accept input - restore 1 MP
        if (y_dancing) { APRestoreMP(0, -1); }
        if (r_dancing) { APRestoreMP(1, -1); }
        if (p_dancing) { APRestoreMP(2, -1); }
    }

    // If an Item is stolen successfully, restore 1 MP
    public byte h_TOBtlOpenFukidashiWinStealItem(uint user_id, byte param_2, uint item, uint steal_result_code)
    {
        byte original_result = TOBtlOpenFukidashiWinStealItem.chain_from(h_TOBtlOpenFukidashiWinStealItem).fnptr!(user_id, param_2, item, steal_result_code);

        // if steal is successful
        if (steal_result_code == 1)
        {
            APRestoreMP(user_id, -1);
        }

        return original_result;
    }

    // If Gil is stolen successfully, restore 1 MP.
    public byte h_TOBtlOpenFukidashiWinStealGil(uint user_id, byte param_2, uint gil_stolen)
    {
        byte original_result = TOBtlOpenFukidashiWinStealGil.chain_from(h_TOBtlOpenFukidashiWinStealGil).fnptr!(user_id, param_2, gil_stolen);

        if (gil_stolen > 0)
        {
            APRestoreMP(user_id, -1);
        }

        return original_result;
    }

    /// <summary>
    ///    Make Cursed characters who have Spellspring require MP.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="com_id"></param>
    /// <param name="param_3"></param>
    /// <param name="param_4"></param>
    /// <returns></returns>
    public unsafe uint h_MsCheckUseCommand(uint chr_id, uint com_id, int param_3, uint param_4)
    {
        uint result = MsCheckUseCommand.chain_from(h_MsCheckUseCommand).fnptr!(chr_id, com_id, param_3, param_4);

        if (result == 0xFFFFFFFF) return result;   // original already rejected it

        int cmd_addr = _MsGetComData.fnptr!(com_id, (byte*)0);
        if (cmd_addr == 0) return result;

        if ((*(uint*)(cmd_addr + 0x14) & 0x10000000) != 0) return result;   // HP-cost commands
        if (FhUtil.get_at<byte>(0x9F68C5) != 0) return result;              // free-cast debug flag

        uint chr_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        uint status = *(uint*)(chr_addr + 0x434);
        bool spellspring = (status & 0x2000) != 0;
        bool cursed = ((status >> 8) & 1) == 1;
        if (!(spellspring && cursed)) return result;

        uint cost = h_MsGetCommandMP(chr_id, com_id);
        int mp = *(int*)(chr_addr + 0x3b8);
        if (mp < param_3 + (int)cost) return 0xFFFFFFFF;   // can't afford: block the cast
        return cost;
    }

    /// <summary>
    ///     Changes Magic Booster, Half/One MP Cost and Spellspring behaviour.
    ///     Curse increases MP cost.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="cmd_id"></param>
    /// <returns> The MP amount the command will use, after considering modifications. </returns>
    public unsafe uint h_MsGetCommandMP(uint chr_id, uint cmd_id)
    {

        int cmd_addr;
        PlySave* ply_save_ptr;
        uint chr_addr;

        AutoAbilityEffectsMap aabimap;
        uint status_map;
        uint mp_cost;
        bool bVar8;

        uint base_amount;
        uint multiplier;
        //uint divisor;

        int alteration_half;
        int alteration_one;
        int alteration_boost;

        cmd_addr = _MsGetComData.fnptr!(cmd_id, (byte*)0);

        int chr_top = FhUtil.get_at<int>(0xA0EBAC); // MsGetChrTop - start of Chr structs
        if (chr_top == 0)
        {
            ply_save_ptr = MsGetSavePlayerPtr.fnptr!(chr_id);
            PlySave ply_save = *(PlySave*)ply_save_ptr;
            status_map = ply_save.status;
            aabimap = ply_save.auto_ability_effects;

        }
        else
        {
            chr_addr = (uint)FFX2.FhCall.MsGetChr.fnptr!(chr_id);
            status_map = *(uint*)(chr_addr + 0x434);
            aabimap = *(AutoAbilityEffectsMap*)(chr_addr + 0x650);
        }

        //mp_cost = 0;
        //mp_cost = 1; // Spellspring now has 1 MP Cost

        alteration_boost = 0;
        alteration_half = 0;
        alteration_one = 0;

        if (cmd_addr != 0)
        {
            // Normal, without spellspring
            if ((status_map & 0x2000) == 0)
            {
                mp_cost = *(byte*)(cmd_addr + 0x26);

                // Curse increases MP cost
                if ((((status_map >> 8) & 1) == 1) && mp_cost != 0) { mp_cost = mp_cost + MP_ALTERATION_CURSE; }
            }
            else
            {
                // Spellspring and SOS Spellspring
                mp_cost = *(byte*)(cmd_addr + 0x26);

                if (mp_cost != 0)
                {
                    mp_cost = 0;
                    if (((status_map >> 8) & 1) == 1)
                    {
                        mp_cost = mp_cost + MP_ALTERATION_CURSE;
                    }

                    //return 0;
                }
            }

                // Initial values (Was used for Spellspring before change above)
                multiplier = 1;
                base_amount = 0;
                //divisor = 1;

                // com_dark check
                if ((*(uint*)(cmd_addr + 0x14) & 0x10000000) == 0)
                {
                    // Half MP Cost
                    bVar8 = aabimap.has_half_mp_cost;
                    //bVar8 = (*(ushort*)(aabimap_addr + 4) & 4) != 0;
                    multiplier = 1;
                    if (bVar8)
                    {
                        //divisor = 2;
                        alteration_half = -1;
                    }
                    //base_amount = 1;
                    base_amount = 0;

                    // One MP Cost
                    if (aabimap.has_one_mp_cost && (mp_cost != 0))
                    //if (((*(ushort*)(aabimap_addr + 4) & 8) != 0) && (mp_cost != 0))
                    {
                        //mp_cost = 1;
                        //divisor = 1;
                        base_amount = 0;

                        alteration_one = -2;
                    }

                    // If character has Magic Booster, and command is Black or White Magic
                    if (((aabimap.has_magic_booster && ((*(byte*)(cmd_addr + 0xe) == 1 || *(byte*)(cmd_addr + 0xe) == 2)))))
                    {
                        //multiplier = 2;
                        //base_amount = 0;

                        multiplier = 1;
                        //base_amount = 2;

                        alteration_boost = 1;
                    }
                }

                //return (base_amount + multiplier * mp_cost) / divisor;
                int base_calc_mp = (int)(base_amount + multiplier * mp_cost);
                int modified_mp = base_calc_mp + alteration_boost + alteration_half + alteration_one;
                uint final_mp_cost;

                if (base_calc_mp > 0)
                {
                    if (modified_mp < 1)
                    {
                        final_mp_cost = 1;
                        return final_mp_cost;
                    }

                    return (uint)modified_mp;
                }

            }

            return 0;

    }

    // When a command consumes HP instead of MP, restore 1 MP (mainly for Dark Knight, Seymour and Ormi)
    public unsafe void h_MsUseChrMP(uint chr_id, uint cmd_id, int amount)
    {
        int iVar1;
        int pCVar2;
        uint uVar3;

        Chr* chr = FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        iVar1 = (int)chr;

        pCVar2 = _MsGetComData.fnptr!(cmd_id, (byte*)0x0);
        uint com_exp_data = *(uint*)(pCVar2 + 0x14);
        bool com_dark = (com_exp_data & 0x10000000) != 0;

        // For commands that expend HP instead of MP
        if (com_dark)
        {
            uVar3 = (uint)int.Clamp(*(int*)(iVar1 + 0x3b4) - amount, 0, *(int*)(iVar1 + 0x384));
            *(int*)(iVar1 + 0x3b4) = (int)uVar3;
            APRestoreMP(chr_id, -1);
            return;
        }

        // For commands that use MP
        uVar3 = (uint)int.Clamp(*(int*)(iVar1 + 0x3b8) - amount, 0, *(int*)(iVar1 + 0x388));
        *(int*)(iVar1 + 0x3b8) = (int)uVar3;
        return;

    }

    /// <summary>
    ///     On command finish, for Alchemist, restore 1 MP for each character hit with an item.
    ///     Using Time Trip (Psychic), replenishes MP.
    /// </summary>
    /// <param name="chr_id"></param>
    /// <param name="param_2"></param>
    /// <param name="param_3"></param>
    /// <returns></returns>
    public unsafe uint h_MsCommandComplete(uint chr_id, int param_2, int param_3)
    {

        Chr* chr = FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        int chr_addr = (int)chr;

        byte num_targets_hit = *(byte*)(chr_addr + 0xec2);
        ushort com_id = *(ushort*)(param_3 + 0xa4);
        uint job_id = FFX2.FhCall.MsGetSaveJob.fnptr!(chr_id);

        // If Alchemist uses an Item, restore MP for each hit
        if (job_id == 0x5003)
        {
            if ((com_id & 0xF000) == 0x2000)
            {
                APRestoreMP(chr_id, -num_targets_hit);
            }
        }

        switch (com_id)
        {
            // Express
            case 0x31eb:
                APRestoreMP(chr_id, -1);
                break;
            // Angelsong
            case 0x309b:
                APRestoreMP(chr_id, -2);
                break;
            // Time Trip
            case 0x31ea:
                APRestoreMP(chr_id, -10);
                break;
        }

        return FFX2.FhCall.MsCommandComplete.chain_from(h_MsCommandComplete).fnptr!(chr_id, param_2, param_3);
    }


    /// <summary>
    ///     Some command / damage function - restore 1 MP on Attack, DK has chance to restore MP when damaged etc.
    /// </summary>
    /// <param name="user_id"></param>
    /// <param name="user"></param>
    /// <param name="target_id"></param>
    /// <param name="target"></param>
    /// <param name="com_id"></param>
    /// <param name="cmd_addr"></param>
    /// <param name="user_MsCommandGetTop"> CommandTop </param>
    /// <param name="param_8"> DamageBufferStatus </param>
    /// <param name="param_9"></param>
    /// <param name="param_10"></param>
    /// <param name="param_11"></param>
    public unsafe void h_FUN_6420C0(byte user_id, Chr* user, int target_id, Chr* target, uint com_id, uint cmd_addr, int user_MsCommandGetTop, DamageBufferStatus* param_8, uint param_9, int param_10, uint param_11) {

        uint target_addr = (uint)target;

        uint tgt_max_hp = *(uint*)(target_addr + 0x384);
        uint tgt_hp = *(uint*)(target_addr + 0x3B4);
        uint missing_hp = tgt_max_hp - tgt_hp;

        FUN_6420C0.chain_from(h_FUN_6420C0).fnptr!(user_id, user, target_id, target, com_id, cmd_addr, user_MsCommandGetTop, param_8, param_9, param_10, param_11);

        DamageBufferStatus dmg_buf_sts = *(DamageBufferStatus*)param_8;
        int damage_hp = dmg_buf_sts.damage_hp;

        uint target_dressphere = *(ushort*)(target_addr + 0x86a);
        if (*(byte*)((target_id + 0x31 + user_MsCommandGetTop)) == 0) {

            // on hit?
            if (param_10 == 0 || param_10 == 9)
            {
                uint user_addr = (uint)user;
                uint user_dressphere = *(ushort*)(user_addr + 0x86a);

                // Attack commands restores 1 MP
                if ((com_id >= 0x302C && com_id <= 0x3031) || com_id == 0x306D || com_id == 0x3123 || com_id == 0x312E || com_id == 0x312F || com_id == 0x321b) {

                    // Yuna Trainer restores 2
                    if (user_dressphere == 0x500C)
                    {
                        APRestoreMP(user_id, -2);
                    }
                    else
                    {
                        APRestoreMP(user_id, -1);
                    }
                }

                // For Dark Knight and Paine Festivalist (Seymour), Chance to restore MP when they're damaged.
                if (damage_hp > 0 && (target_dressphere == 0x5006 || target_dressphere == 0x501F))
                {
                    int x = FFX2.FhCall.MsGetRndChr.fnptr!(user_id, 0);
                    int random = FhCall.brnd.fnptr!(x) % 10;
                    if (random < 5)
                    {
                        APRestoreMP((byte)target_id, -1);
                    }
                }

                // Dressphere specific actions
                if (user_dressphere != 0) {

                    switch (user_dressphere)
                    {

                        case 0x5001:
                            // Give Trigger Happy a chance to restore MP with hits
                            if (com_id == 0x3032)
                            {
                                int x = FFX2.FhCall.MsGetRndChr.fnptr!(user_id, 0);
                                int random = FhCall.brnd.fnptr!(x) % 10;
                                if (random < 4)
                                {
                                    APRestoreMP(user_id, -1);
                                }
                            }
                            break;
                        case 0x5002:
                            // Blue Bullet commands restore 1 MP on hit
                            if (com_id > 0x3047 && com_id < 0x3058)
                            {
                                APRestoreMP(user_id, -1);
                            }
                            break;
                        case 0x5004:
                        case 0x5005:
                        case 0x5011:
                        case 0x5012:
                        case 0x5013:
                        case 0x5014:
                        case 0x5015:
                        case 0x5016:
                        case 0x5017:
                        case 0x501B:
                        case 0x501D:
                            // Any damage, not from Attack as that already grants AP above and not healing
                            if ( damage_hp > 0 && com_id != 0x3032 && com_id != 0x3023 && com_id != 0x312E && com_id != 0x302D )
                            {
                                APRestoreMP(user_id, -1);
                            }
                            break;
                        case 0x500A:
                        case 0x5010:
                            // Restore AP on heal
                            dmg_buf_sts = *(DamageBufferStatus*)param_8;
                            damage_hp = dmg_buf_sts.damage_hp;

                            if (damage_hp < 0 && missing_hp > 0)
                            {
                                APRestoreMP(user_id, -1);
                            }
                            break;
                        case 0x500D:
                            // Lady Luck - Dice commands have a chance to restore MP
                            if (com_id == 0x30EB || com_id == 0x30EC || com_id == 0x317D || com_id == 0x317E || com_id == 0x317F || com_id == 0x3180)
                            {
                                int x = FFX2.FhCall.MsGetRndChr.fnptr!(user_id, 0);
                                int random = FhCall.brnd.fnptr!(x) % 10;
                                if (random < 3)
                                {
                                    APRestoreMP(user_id, -1);
                                }
                            }
                            break;
                        case 0x500F:
                            // Floral Fallal, Whirl spells generate MP
                            if (com_id > 0x310e && com_id < 0x3113)
                            {
                                APRestoreMP(user_id, -1);
                            }
                            break;
                        case 0x501c:
                            // Psychic - Back attacks generates MP
                            if (damage_hp > 0 && dmg_buf_sts.back_attack == 1)
                            {
                                APRestoreMP(user_id, -2);
                            }
                            break;
                        default:
                            break;
                    }

                }

            }

        }
    }

    public unsafe override bool init(FhModContext mod_context, FileStream global_state_file)
    {

        return FUN_6420C0.hook(this, h_FUN_6420C0)
            && TOBtlOpenFukidashiWinStealItem.hook(this, h_TOBtlOpenFukidashiWinStealItem)
            && TOBtlOpenFukidashiWinStealGil.hook(this, h_TOBtlOpenFukidashiWinStealGil)
            && FFX2.FhCall.CalculateStats.hook(this, h_CalculateStats)
            && MsSetRamChrAbility.hook(this, h_MsSetRamChrAbility)
            && kySetSkill.hook(this, h_kySetSkill)
            && FFX2.FhCall.TOBtlSetATBChr.hook(this, h_TOBtlSetATBChr)
            && FFX2.FhCall.MsCommandComplete.hook(this, h_MsCommandComplete)
            && MsUseChrMP.hook(this, h_MsUseChrMP)
            && MsGetCommandMP.hook(this, h_MsGetCommandMP)
            && MsCheckUseCommand.hook(this, h_MsCheckUseCommand)
            && FUN_002428E0.hook(this, h_FUN_002428E0);
    }

}
