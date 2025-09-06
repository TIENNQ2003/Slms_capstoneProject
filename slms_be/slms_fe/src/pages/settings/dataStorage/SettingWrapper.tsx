import { Button } from 'antd';
import DataStorageModal from './DataStorage';
import { useState } from 'react';

export const SettingPageWrapper = () => {
  const [open, setOpen] = useState(false);

  return (
    <>
      <Button onClick={() => setOpen(true)}>Mở Modal</Button>
      <DataStorageModal open={open} onCancel={() => setOpen(false)} />
    </>
  );
};
