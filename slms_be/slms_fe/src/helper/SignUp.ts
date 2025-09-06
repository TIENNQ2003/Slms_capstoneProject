import axios from 'axios';

export async function getUserIdFromTokenGoogle(accessToken) {
  try {
    const response = await axios.get(
      'https://www.googleapis.com/oauth2/v3/tokeninfo',
      {
        params: {
          access_token: accessToken,
        },
      }
    );
    const userId = response.data.sub;
    console.log('User ID:', userId);
    return userId;
  } catch (error) {
    console.error(
      'Error fetching token info:',
      error.response ? error.response.data : error.message
    );
    throw error;
  }
}
