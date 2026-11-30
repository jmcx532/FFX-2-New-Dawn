/// <remarks>
///     Implements buff stealing behaviour for Judgment.
/// </remarks>
namespace Fahrenheit.Mods.NewDawn;


[FhLoad(FhGameId.FFX2)]
public partial class SuperbossModule : FhModule
{

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_MsCommandExe(uint chr_id, int arg2, int arg3);
    public static FhMethodHandle<d_MsCommandExe> MsCommandExe
        => new(new FhMethodLocation("FFX-2.exe", 0x2402c0));

    private MonPrivVarsModule? _MonPrivVars;

    public SuperbossModule() { }

    /*
    public unsafe uint h_MsCommandComplete(uint chr_id, int param_2, int param_3)
    {
        uint result = FFX2.FhCall.MsCommandComplete.chain_from(h_MsCommandComplete).fnptr!(chr_id, param_2, param_3);

        int user_addr = (int)FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        ushort last_used_command = *(ushort*)(user_addr + 0x870);
        ushort user_mon_id = *(ushort*)(user_addr + 0xe);
        byte mon_oversouled = *(byte*)(user_addr + 0x3a9);

        if (last_used_command == 0x4038 && user_mon_id == 0x1098)
        {
            uint paragon_target_addr;

            if (mon_oversouled == 1)
            {
                paragon_target_addr = (uint)_MonPrivVars!.GenericPrivVarGetter(0, 2, 0);
            }
            else
            {
                paragon_target_addr = (uint)_MonPrivVars!.GenericPrivVarGetter(0, 1, 0) + 144;
            }


            uint paragon_target = *(uint*)(paragon_target_addr);

            int tgt_addr = (int)FFX2.FhCall.MsGetChr.fnptr!(paragon_target);

            for (int i = 0; i < 14; i++)
            {

                if (*(sbyte*)(tgt_addr + 0x438 + i) > 0)
                {
                    *(sbyte*)(user_addr + 0x438 + i) = 5;
                    *(sbyte*)(user_addr + 0x4b4 + i) = 5;

                }

            }

        }

        return result;
    }*/

    public unsafe uint h_MsCommandExe(uint chr_id, int arg2, int arg3)
    {
        uint original_result = MsCommandExe.chain_from(h_MsCommandExe).fnptr!(chr_id, arg2, arg3);

        int user_addr = (int)FFX2.FhCall.MsGetChr.fnptr!(chr_id);
        ushort user_mon_id = *(ushort*)(user_addr + 0xe);
        byte mon_oversouled = *(byte*)(user_addr + 0x3a9);

        //Post-hook
        uint command_used = (uint)*(ushort*)(arg3 + 0xa4);

        // Experiment death animation command
        if (command_used == 0x4038 && user_mon_id == 0x1098)
        {
            uint paragon_target_addr;

            if (mon_oversouled == 1)
            {
                paragon_target_addr = (uint)_MonPrivVars!.GenericPrivVarGetter(0, 2, 0);
            }
            else
            {
                paragon_target_addr = (uint)_MonPrivVars!.GenericPrivVarGetter(0, 1, 0) + 144;
            }


            uint paragon_target = *(uint*)(paragon_target_addr);

            int tgt_addr = (int)FFX2.FhCall.MsGetChr.fnptr!(paragon_target);

            for (int i = 0; i < 14; i++)
            {

                if (*(sbyte*)(tgt_addr + 0x438 + i) > 0)
                {
                    *(sbyte*)(user_addr + 0x438 + i) = 4;
                    *(sbyte*)(user_addr + 0x4b4 + i) = 4;
                }
            }
        }

        return original_result;

    }

    public override bool init(FhModContext mod_context, FileStream global_state_file)
    {

        return MsCommandExe.hook(this, h_MsCommandExe)
            && new FhModuleHandle<MonPrivVarsModule>(this).try_get_module(out _MonPrivVars);

    }

}
