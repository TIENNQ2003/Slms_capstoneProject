import React from 'react';
import BaseCommentComponent from './BaseCommentComponent';

interface CommentTikToksProps {
  postId: string;
}

const CommentTiktoks: React.FC<CommentTikToksProps> = ({ postId }) => {
  return <BaseCommentComponent postId={postId} platform="tiktok" />;
};
export default CommentTiktoks;