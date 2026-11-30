/// <remarks>
///     Makes it easier to access the Level 5 Experiment fight.
///     Allows you to obtain Force of Nature in the first proper runthrough of the New Cave.
///
///     Sets the appropriate save flags after the Experiment / Machina Panzer uses it's death animation command.
/// </remarks>

namespace Fahrenheit.Mods.NewDawn;

[FhLoad(FhGameId.FFX2)]
public partial class QOLModule : FhModule
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_MsCommandExe(uint chr_id, int arg2, int arg3);
    public static FhMethodHandle<d_MsCommandExe> MsCommandExe
        => new(new FhMethodLocation("FFX-2.exe", 0x2402c0));

    public QOLModule() { }

    public unsafe uint h_MsCommandExe(uint chr_id, int arg2, int arg3)
    {
        uint original_result = MsCommandExe.chain_from(h_MsCommandExe).fnptr!(chr_id, arg2, arg3);

        //Post-hook
        uint command_used = (uint)*(ushort*)(arg3 + 0xa4);

        // Experiment death animation command
        if (command_used == 0x4127)
        {
            FhUtil.set_at<ushort>(0x9F9294, 15); // Attack Assembly A quantity
            FhUtil.set_at<ushort>(0x9F9296, 15); // Attack Assembly S quantity
            FhUtil.set_at<ushort>(0x9F9298, 15); // Attack Assembly Z quantity

            FhUtil.set_at<ushort>(0x9F929A, 15); // Defense Assembly A quantity
            FhUtil.set_at<ushort>(0x9F929C, 15); // Defense Assembly S quantity
            FhUtil.set_at<ushort>(0x9F929E, 15); // Defense Assembly Z quantity

            FhUtil.set_at<ushort>(0x9F92A0, 15); // Defense Assembly A quantity
            FhUtil.set_at<ushort>(0x9F92A2, 15); // Defense Assembly S quantity
            FhUtil.set_at<ushort>(0x9F92A4, 15); // Defense Assembly Z quantity

        }

        //Machina Panzer death animation
        if (command_used == 0x41B4)
        {
            // 0x9F8510 + 0x47D
            byte new_cave_bitfield = FhUtil.get_at<byte>(0x9f898d);
            FhUtil.set_bit<byte>(ref new_cave_bitfield, 0, true);

            FhUtil.set_at<byte>(0x9f898d, new_cave_bitfield);
        }

            return original_result;
    }

    public override bool init(FhModContext mod_context, FileStream global_state_file)
    {

        return MsCommandExe.hook(this, h_MsCommandExe);

    }

}


