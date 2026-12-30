using System;

namespace A3D
{
    public interface IRemoteAsset
    {
        void Download(Uri uri, Action<IRemoteAsset> callback);
    }
}
