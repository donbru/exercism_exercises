public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        throw new NotImplementedException("Please implement the static TelemetryBuffer.ToBuffer() method");
    }

    public static long FromBuffer(byte[] buffer)
    {
        int numBytesInBuffer = 0; 
        int nextBufferIndex = 0; 
        if (buffer[0] > 200)
        {
            numBytesInBuffer = 256 - buffer[0];
            nextBufferIndex = 1; 
        }

        for (int bufferIndex = nextBufferIndex; bufferIndex <= numBytesInBuffer)
        {
            BitConverter.
        }

        return 11; 
    }
}
