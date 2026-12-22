using System.Collections.Concurrent;
using System.Diagnostics;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace WinAudioCaptureNet
{
    public class MixHandler
    {
        public AudioCaptureHelper Helper { get; set; }
        public Process CurrentProcess { get; set; }

        public ConcurrentQueue<byte[]> Buffer { get; set; }
        public BufferedWaveProvider BufferedWave { get; set; }

        public MixHandler(AudioCaptureHelper helper, Process currentProcess)
        {
            Helper = helper;
            CurrentProcess = currentProcess;

            Buffer = new ConcurrentQueue<byte[]>();
            BufferedWave = new BufferedWaveProvider(WasapiCapture.GetDefaultCaptureDevice().AudioClient.MixFormat)
            {
                DiscardOnBufferOverflow = true
            };
        }
    }
}
