import { ObjectPlatform } from '../enum/ObjectPlatform';

export interface Object {
  name: string;
  url: string;
  objectPlatForm: ObjectPlatform;
  type: string;
}

export interface ObjectDetail {
  name: string;
  pageId: string;
  url: string;
  source: string[];
  type: string[];
  accountName: string;
  likeCount: number;
  description: string;
  note: string;
  isActive: boolean;
  createdDate: Date;
  objectPlatform: string;
}

export interface ObjectPostData {
  objectId: string;
  objectName: string;
  objectPlatform: string;
  objectType: string;
  totalPosts: number;
}

export interface ICreateObjectCommand {
  Name: string; // PascalCase
  Url: string; // PascalCase
  ObjectPlatform: number; // PascalCase
  Type: string; // PascalCase
  SecObjectId?: string;
  OriginId?: string; // PascalCase
}

export interface ImportExcelObjectRequest {
  CreateObjects: ICreateObjectCommand[]; // PascalCase
}
