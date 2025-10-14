package com.ollieinteractive.store;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.Gravity;
import android.webkit.WebResourceRequest;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.Button;
import android.widget.FrameLayout;
import android.os.Handler;
import android.os.Looper;
import android.graphics.Color;
import android.graphics.drawable.GradientDrawable;
import android.widget.ImageButton;

import com.unity3d.player.UnityPlayer;

public class WebViewActivity extends Activity {
    public static final String EXTRA_URL = "extra_url";

    private WebView webView;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        String url = getIntent().getStringExtra(EXTRA_URL);

        FrameLayout layout = new FrameLayout(this);

        webView = new WebView(this);
        webView.getSettings().setJavaScriptEnabled(true);
        webView.setOverScrollMode(WebView.OVER_SCROLL_NEVER);

        webView.setWebViewClient(new WebViewClient() {
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                Uri uri = request.getUrl();
                String scheme = uri.getScheme();

                if (scheme != null && scheme.equalsIgnoreCase("fastspring")) {
                    Intent intent = new Intent(Intent.ACTION_VIEW, uri);
                    intent.setFlags(Intent.FLAG_ACTIVITY_CLEAR_TOP | Intent.FLAG_ACTIVITY_SINGLE_TOP);
                    startActivity(intent);
                    finish();
                    return true;
                }

                return false; // allow normal navigation
            }
        });
        
        if (url != null) {
            webView.loadUrl(url);
        }

        // Close button overlay
        // 1 - Create background circle
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(Color.parseColor("#5B2EFF"));
        bg.setShape(GradientDrawable.OVAL);
        bg.setStroke(3, Color.WHITE);
        
        // 2 - Create the button
        ImageButton closeButton = new ImageButton(this);
        closeButton.setImageResource(android.R.drawable.ic_menu_close_clear_cancel);
        closeButton.setColorFilter(Color.WHITE);
        closeButton.setBackground(bg);
        closeButton.setScaleType(ImageButton.ScaleType.CENTER);
        
        // Reduce padding
        int padding = (int) (8 * getResources().getDisplayMetrics().density);
        closeButton.setPadding(padding, padding, padding, padding);
        
        // 3 - 40dp circle
        int sizeInDp = 40;
        int sizeInPx = (int) (sizeInDp * getResources().getDisplayMetrics().density);
        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(sizeInPx, sizeInPx);
        lp.gravity = Gravity.TOP | Gravity.END;
        lp.topMargin = (int) (8 * getResources().getDisplayMetrics().density);
        lp.rightMargin = (int) (8 * getResources().getDisplayMetrics().density);
        
        // Close action
        closeButton.setOnClickListener(v -> finish());
        
        // Add views
        layout.addView(webView);
        layout.addView(closeButton, lp);
        
        setContentView(layout);
    }
    
    @Override
    public void finish() {
        super.finish();
        overridePendingTransition(0, android.R.anim.fade_out);
    }
}