import { ObjectPlatform } from '../enum/ObjectPlatform';

export interface CreateObject {
  name: string;
  url: string;
  objectPlatform: ObjectPlatform;
  type: string;
}
