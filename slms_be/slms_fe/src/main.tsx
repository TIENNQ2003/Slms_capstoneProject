import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App.tsx';
import './index.css';
import { store, persistor } from './redux/store.ts';
import { Provider } from 'react-redux';
import { PersistGate } from 'redux-persist/integration/react';
import { GoogleOAuthProvider } from '@react-oauth/google';
import { App as AntdApp } from 'antd';
import { QueryClientProvider } from '@tanstack/react-query';
import { queryClient } from './configs/queryClient.ts';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <GoogleOAuthProvider clientId="241129320821-mfhpe2sgqh1khk8v7di5nulk9o71v0aq.apps.googleusercontent.com">
      <PersistGate persistor={persistor}>
        <Provider store={store}>
          <QueryClientProvider client={queryClient}>
            <AntdApp>
              <App />
            </AntdApp>
            <ReactQueryDevtools initialIsOpen={false} />
          </QueryClientProvider>
        </Provider>
      </PersistGate>
    </GoogleOAuthProvider>
  </React.StrictMode>
);
