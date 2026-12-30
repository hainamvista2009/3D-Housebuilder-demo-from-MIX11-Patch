using System;
using System.IO;
using System.Net;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Resources;

namespace A3D
{
    public enum AssetState
    {
        Idle,
        Downloading,
        Canceled,
        Failed,
        Ready
    }

    public class Asset : IRemoteAsset
    {
        public Stream Stream
        {
            get;
            private set;
        }

        public Exception Error
        {
            get;
            private set;
        }

        public AssetState State
        {
            get;
            private set;
        }

        public long BytesReceived { get; private set; }
        public long TotalBytesToReceive { get; private set; }
        public double DownloadProgress
        {
            get
            {
                return BytesReceived / (double)TotalBytesToReceive;
            }
        }

        private WebClient m_Client;
        private OpenReadCompletedEventHandler m_DownloadHandler;
        private DownloadProgressChangedEventHandler m_DownloadProgressHandler;
        private Action<Asset> m_DownloadCallback;

        public Asset()
        {
            State = AssetState.Idle;
            m_DownloadHandler = new OpenReadCompletedEventHandler(OnOpenReadCompleted);
            m_DownloadProgressHandler = new DownloadProgressChangedEventHandler(OnDownloadProgressChanged);
        }

        public void Download(Uri uri, Action<IRemoteAsset> callback)
        {
            if (m_Client != null)
            {
                return;
            }

            m_DownloadCallback = callback;

            State = AssetState.Downloading;
            m_Client = new WebClient();
            m_Client.OpenReadCompleted += m_DownloadHandler;
            m_Client.DownloadProgressChanged += m_DownloadProgressHandler;
            m_Client.OpenReadAsync(uri);
        }

        protected virtual void OnDownloaded()
        {
        }

        void OnDownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            BytesReceived = e.BytesReceived;
            TotalBytesToReceive = e.TotalBytesToReceive;
        }

        void OnOpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
        {
            if ((Error = e.Error) != null)
            {
                State = AssetState.Failed;
            }
            else
            {
                State = AssetState.Ready;
            }
            Stream = e.Result;

            OnDownloaded();

            m_DownloadCallback(this);
        }

        public void Cancel()
        {
            if (m_Client != null)
            {
                State = AssetState.Canceled;
                m_Client.OpenReadCompleted -= m_DownloadHandler;
                m_Client.DownloadProgressChanged -= m_DownloadProgressHandler;
                m_Client.CancelAsync();
                m_Client = null;
            }
        }

        public void FromResource(Uri uri)
        {
            StreamResourceInfo info = Application.GetResourceStream(uri);
            if (info != null)
            {
                State = AssetState.Ready;
                Stream = info.Stream;

                OnDownloaded();
            }
            else
            {
                State = AssetState.Failed;
            }
        }
        protected void FreeAssetMemory()
        {
            Stream = null;
        }
    }
}
