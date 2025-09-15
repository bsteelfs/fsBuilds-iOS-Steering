package com.ollieinteractive.store;

import android.content.Intent;
import com.unity3d.player.UnityPlayerActivity;
import com.unity3d.player.UnityPlayer;

import com.ollieinteractive.store.ChromeCustomTabsProvider;

public class CustomUnityPlayerActivity extends UnityPlayerActivity {
    @Override
    protected void onStart() {
        super.onStart();
        ChromeCustomTabsProvider.setUnityActivity(this);
    }

    @Override
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        setIntent(intent);

        String url = intent.getDataString();
        if (url != null) {
            UnityPlayer.UnitySendMessage(
                "DeepLinkHandler", 
                "OnDeepLinkActivated",
                url
            );
        }
    }
}