import React from 'react';
import BaseCommentComponent from './BaseCommentComponent';

interface CommentFacebooksProps {
  postId: string;
}

const CommentFacebooks: React.FC<CommentFacebooksProps> = ({ postId }) => {
  return <BaseCommentComponent postId={postId} platform="facebook" />;
};

export default CommentFacebooks;