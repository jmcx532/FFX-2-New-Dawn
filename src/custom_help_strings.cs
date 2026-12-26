using TerraFX.Interop.Windows;

namespace Fahrenheit.Mods.NewDawn;

[FhLoad(FhGameId.FFX2)]
public partial class CustomHelpStringsModule : FhModule
{
    [StructLayout(LayoutKind.Sequential)]
    public struct TOGetRomDataPkt
    {
        public nint name_loc;
        public nint help_loc;
        public uint icon;
        public uint mp_cost;
        public uint unk1; // always 0?
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int MsGetComData(uint id, byte* arg2);
    public static FhCallHandle<MsGetComData> _MsGetComData =>
        new(new FhCallLocation("FFX-2.exe", 0x225130));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_TOGetRomData(int id, TOGetRomDataPkt* arg2);
    public static FhCallHandle<d_TOGetRomData> TOGetRomData =>
        new(new FhCallLocation("FFX-2.exe", 0x39b2a0));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_FUN_0035D100(uint id);
    public static FhCallHandle<d_FUN_0035D100> FUN_0035D100 =>
        new(new FhCallLocation("FFX-2.exe", 0x35d100));

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_TOGetEasyMesWH(byte* param_1, float* param_2, float* param_3);
    public static FhCallHandle<d_TOGetEasyMesWH> TOGetEasyMesWH =>
        new(new FhCallLocation("FFX-2.exe", 0x392ca0));


    private static nint[] command_help_strings = new nint[27];
    private static string[] _command_help_strings = [
        "Attack one enemy, piercing certain kinds of armor. User gains 1 MP.", // P. Attack
        "Attack one enemy. User gains 1 MP.", // Attack
        "Attack one enemy. User gains 2 MP.", // Attack (Thief, Logos)
        "Press {BTN:33} repeatedly during allotted time for multiple hits. Hits have a chance to restore MP.", // Trigger Happy
        "Strike quickly with reduced recovery time.", // Quick Shot
        "Restore MP and raise the user's Strength and Accuracy.", // Nonpareil
        "Boost offenses at the cost of defense.", // Eclipse
        "Restore MP and raise the user's Magic.", // Focus
        "Restore MP and raise the user's Strength.", // Hone Edge
        "Maximise the party's defenses while you dance.", // Magical Masque
        "Boost the party's max HP and grants Regen while dancing.", // Carnival Cancan
        "Raise the party's Accuracy and Evasion.", // Perfect Pitch
        "Restore MP to the party and raise Magic Defense.", // Enchant
        "Steal rare items, gil and HP from one enemy.", // Master Thief
        "Damage one enemy by rolling two dice. Hits have a chance to restore MP.", // Two Dice
        "Damage all enemies by rolling four dice. Hits have a chance to restore MP.", // Four Dice
        "Greatly reduces physical and magical damage inflicted upon the user.", // Excellence
        "Attack with bullets containing fiend skills. 1 MP is refunded per hit.", // Blue Bullet
        "Boost the user's Strength but lose control of her actions. Restores MP.", // Berserk
        "Dance to sustain various effects. Regain MP while dancing.", // Dance

        "Raise one ally's Strength and Defense.", // Rally
        "Steal items from one enemy. A successful steal restores 1 MP.", // Steal
        "Steal gil from one enemy. A successful steal restores 1 MP.", // Pilfer Gil
        "Always steal items from one enemy. A successful steal restores 1 MP.", // Sticky Fingers
        "Steal items and damage one enemy. A successful steal restores 1 MP.", // Mug, Mugger Ghiki
        "Steal gil and damage one enemy. A successful steal restores 1 MP.", // Nab Gil, Sneaky Ghiki
        "Additional skills.", // Extra Skills

    ];

    // Module constructor
    public CustomHelpStringsModule() {

    }

    private static bool HELP_STRINGS_CONSTRUCTED = false;
    public unsafe void construct_help_strings()
    {
        // TODO: Remove the IMPLICIT_CJK_EXTENSION flag once names are fully translated
        for (int i = 0; i < command_help_strings.Length; i++)
        {
            ReadOnlySpan<byte> com_help_utf8 = Encoding.UTF8.GetBytes(_command_help_strings[i]);
            int com_help_len = FhEncoding.compute_encode_buffer_size(com_help_utf8, flags: FhEncodingFlags.IMPLICIT_CJK_EXTENSION);
            void* help_ptr = NativeMemory.AllocZeroed((nuint)com_help_len + 1);
            _ = FhEncoding.encode(com_help_utf8, new(help_ptr, com_help_len), flags: FhEncodingFlags.IMPLICIT_CJK_EXTENSION);
            command_help_strings[i] = (nint)help_ptr;
            HELP_STRINGS_CONSTRUCTED = true;
        }
    }

    // Hooked functions
    public unsafe int h_MsGetComData(uint id, byte* arg2) {
        return _MsGetComData.chain_from(h_MsGetComData).fnptr!(id, arg2);
    }

    public unsafe void h_TOGetEasyMesWH(byte* param_1, float* param_2, float* param_3)
    {
        TOGetEasyMesWH.chain_from(h_TOGetEasyMesWH).fnptr!(param_1, param_2, param_3);
    }

    /// <summary>
    ///    Enables custom help strings in battle.
    /// </summary>
    /// <param name="id"></param>
    public unsafe void h_FUN_0035D100(uint id)
    {
        if (!HELP_STRINGS_CONSTRUCTED)
        {
            construct_help_strings();
        }

        byte* ptr_help = null;
        uint out_data_base = 0;

        float* DAT_011b7cf0 = FhUtil.ptr_at<float>(0xdb7cf0);
        float* DAT_011b7cf4 = FhUtil.ptr_at<float>(0xdb7cf4);

        byte* DAT_011b7d00 = FhUtil.ptr_at<byte>(0xdb7d00);

        // buffer clear
        Span<byte> destination = new(DAT_011b7d00, 0x100);
        destination.Clear();

        // get original help string
        int iVar2 = h_MsGetComData(id, (byte*)&out_data_base);
        ptr_help = (byte*)((uint)*(ushort*)(iVar2 + 4) + out_data_base);

        // string alterations
        switch (id){
            case 0x302d:
            case 0x302f:
            case 0x30c3:
                ptr_help = (byte*)command_help_strings[0];
                break;
            case 0x302c:
            case 0x3030:
            case 0x3031:
            case 0x312f:
            case 0x3123:
            case 0x312e:
                ptr_help = (byte*)command_help_strings[1];
                break;
            case 0x302E:
            case 0x321B:
                ptr_help = (byte*)command_help_strings[2];
                break;
            case 0x3032:
                ptr_help = (byte*)command_help_strings[3];
                break;
            case 0x306D:
            case 0x31F5:
                ptr_help = (byte*)command_help_strings[4];
                break;
            case 0x3079:
                ptr_help = (byte*)command_help_strings[5];
                break;
            case 0x308B:
                ptr_help = (byte*)command_help_strings[6];
                break;
            case 0x30A3:
                ptr_help = (byte*)command_help_strings[7];
                break;
            case 0x3043:
                ptr_help = (byte*)command_help_strings[8];
                break;
            case 0x3096:
                ptr_help = (byte*)command_help_strings[9];
                break;
            case 0x3098:
                ptr_help = (byte*)command_help_strings[10];
                break;
            case 0x30A1:
                ptr_help = (byte*)command_help_strings[11];
                break;
            case 0x30A4:
                ptr_help = (byte*)command_help_strings[12];
                break;
            case 0x30C5:
                ptr_help = (byte*)command_help_strings[13];
                break;
            case 0x30EB:
                ptr_help = (byte*)command_help_strings[14];
                break;
            case 0x30EC:
                ptr_help = (byte*)command_help_strings[15];
                break;
            case 0x31EF:
                ptr_help = (byte*)command_help_strings[16];
                break;
            case 0x300a:
                ptr_help = (byte*)command_help_strings[17];
                break;
            case 0x3089:
                ptr_help = (byte*)command_help_strings[18];
                break;
            case 0x300c:
                ptr_help = (byte*)command_help_strings[19];
                break;
            case 0x3225:
                ptr_help = (byte*)command_help_strings[20];
                break;
            case 0x30bf:
                ptr_help = (byte*)command_help_strings[21];
                break;
            case 0x30c0:
                ptr_help = (byte*)command_help_strings[22];
                break;
            case 0x30c4:
                ptr_help = (byte*)command_help_strings[23];
                break;
            case 0x30d5:
            case 0x3174:
                ptr_help = (byte*)command_help_strings[24];
                break;
            case 0x30db:
            case 0x3175:
                ptr_help = (byte*)command_help_strings[25];
                break;
            case 0x300b:
                ptr_help = (byte*)command_help_strings[26];
                break;

        }

        TOGetEasyMesWH.chain_from(h_TOGetEasyMesWH).fnptr!(ptr_help, DAT_011b7cf0, DAT_011b7cf4);

        // buffer fill
        int length = 0;
        while (length < destination.Length && ptr_help[length] != 0)
            length++;

        if (length < destination.Length)
        {
            new ReadOnlySpan<byte>(ptr_help, length + 1).CopyTo(destination);
        }

        int DAT_011b7ce0 = FhUtil.get_at<int>(0xdb7ce0);
        if (DAT_011b7ce0 != 1)
        {
            FhUtil.set_at<int>(0xdb7ce0, 1);
            FhUtil.set_at<int>(0xdb7ce8, 0);
        }

    }

    /// <summary>
    /// Enables custom help strings in Abilities menu.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="pkt"></param>
    public unsafe void h_TOGetRomData(int id, TOGetRomDataPkt* pkt)
    {
        uint out_data_base = 0;
        ushort* puVar4;

        if (!HELP_STRINGS_CONSTRUCTED)
        {
            construct_help_strings();
        }

        if ((id >> 0xc & 0xfff) == 3)
        {
            puVar4 = (ushort*)h_MsGetComData((uint)id, (byte*)&out_data_base);
            int com_addr = (int)puVar4;
            pkt->name_loc = (nint)(*puVar4 + out_data_base);
            pkt->help_loc = (nint)(puVar4[2] + out_data_base);
            pkt->icon = *(byte*)(com_addr + 0x77);
            pkt->mp_cost = *(byte*)((int)puVar4 + 0x26);
            pkt->unk1 = 0;

            // string alterations
            switch (id)
            {
                case 0x302d:
                case 0x302f:
                case 0x30c3:
                    pkt->help_loc = command_help_strings[0];
                    break;
                case 0x302c:
                case 0x3030:
                case 0x3031:
                case 0x312f:
                case 0x3123:
                case 0x312e:
                    pkt->help_loc = command_help_strings[1];
                    break;
                case 0x302E:
                case 0x321B:
                    pkt->help_loc = command_help_strings[2];
                    break;
                case 0x3032:
                    pkt->help_loc = command_help_strings[3];
                    break;
                case 0x306D:
                case 0x31F5:
                    pkt->help_loc = command_help_strings[4];
                    break;
                case 0x3079:
                    pkt->help_loc = command_help_strings[5];
                    break;
                case 0x308B:
                    pkt->help_loc = command_help_strings[6];
                    break;
                case 0x30A3:
                    pkt->help_loc = command_help_strings[7];
                    break;
                case 0x3043:
                    pkt->help_loc = command_help_strings[8];
                    break;
                case 0x3096:
                    pkt->help_loc = command_help_strings[9];
                    break;
                case 0x3098:
                    pkt->help_loc = command_help_strings[10];
                    break;
                case 0x30A1:
                    pkt->help_loc = command_help_strings[11];
                    break;
                case 0x30A4:
                    pkt->help_loc = command_help_strings[12];
                    break;
                case 0x30C5:
                    pkt->help_loc = command_help_strings[13];
                    break;
                case 0x30EB:
                    pkt->help_loc = command_help_strings[14];
                    break;
                case 0x30EC:
                    pkt->help_loc = command_help_strings[15];
                    break;
                case 0x31EF:
                    pkt->help_loc = command_help_strings[16];
                    break;
                case 0x300A:
                    pkt->help_loc = command_help_strings[17];
                    break;
                case 0x3089:
                    pkt->help_loc = command_help_strings[18];
                    break;
                case 0x300c:
                    pkt->help_loc = command_help_strings[19];
                    break;
                case 0x3225:
                    pkt->help_loc = command_help_strings[20];
                    break;
                case 0x30bf:
                    pkt->help_loc = command_help_strings[21];
                    break;
                case 0x30c0:
                    pkt->help_loc = command_help_strings[22];
                    break;
                case 0x30c4:
                    pkt->help_loc = command_help_strings[23];
                    break;
                case 0x30d5:
                case 0x3174:
                    pkt->help_loc = command_help_strings[24];
                    break;
                case 0x30db:
                case 0x3175:
                    pkt->help_loc = command_help_strings[25];
                    break;
                case 0x300b:
                    pkt->help_loc = command_help_strings[26];
                    break;

            }

            return;
        }
        else
        {
            TOGetRomData.chain_from(h_TOGetRomData).fnptr!(id, pkt);
        }

    }

    public unsafe override bool init(FhModContext mod_context, FileStream global_state_file)
    {
        return _MsGetComData.hook(this, h_MsGetComData)
            && FUN_0035D100.hook(this, h_FUN_0035D100)
            && TOGetEasyMesWH.hook(this, h_TOGetEasyMesWH)
            && TOGetRomData.hook(this, h_TOGetRomData);
    }

}


