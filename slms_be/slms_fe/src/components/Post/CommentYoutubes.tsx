import React from 'react';
import BaseCommentComponent from './BaseCommentComponent';

interface CommentYoutubesProps {
  postId: string;
}

const CommentYoutubes: React.FC<CommentYoutubesProps> = ({ postId }) => {
  return <BaseCommentComponent postId={postId} platform="youtube" />;
};

export default CommentYoutubes;
