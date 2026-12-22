using System.Runtime.InteropServices;
using NAudio.Wasapi.CoreAudioApi.Interfaces;
using IAudioClient = NAudio.CoreAudioApi.Interfaces.IAudioClient;

namespace WinAudioCaptureNet
{
    [StructLayout(LayoutKind.Sequential)]
    public class CompletionHandler : IActivateAudioInterfaceCompletionHandler, IAgileObject
    {
        public IAudioClient client;

        public int hr = HRESULT.E_FAIL;
        public IntPtr eventFinished;

        public CompletionHandler()
        {
            eventFinished = Kernel32.CreateEvent(IntPtr.Zero, false, false, null);
        }

        public void ActivateCompleted(IActivateAudioInterfaceAsyncOperation operation)
        {
            operation.GetActivateResult(out hr, out var obj);
            client = (IAudioClient)obj;
            Kernel32.SetEvent(eventFinished);
        }
    }
}
