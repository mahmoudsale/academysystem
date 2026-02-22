/*
WHATSAPP BUSINESS API INTEGRATION GUIDE
========================================

This guide explains how to set up and configure WhatsApp Business API integration
for the Academy Solution.

## Prerequisites

1. **WhatsApp Business Account**: You need a WhatsApp Business Account
2. **Facebook Business Manager**: Connected to your WhatsApp Business Account
3. **WhatsApp Business API Access**: Approved by Meta/Facebook

## Configuration Steps

### 1. Get WhatsApp Business API Credentials

1. Go to [Facebook Developers](https://developers.facebook.com/)
2. Create a new app or use existing Business app
3. Add WhatsApp product to your app
4. Get the following credentials:
   - **Access Token**: Permanent token for API access
   - **Phone Number ID**: Unique ID for your WhatsApp number
   - **Business Account ID**: Your WhatsApp Business Account ID
   - **API Version**: Usually "v18.0" (latest stable)

### 2. Configure Site Settings

In your Academy admin panel, go to Site Settings and configure:

- **IsWhatsAppEnabled**: Set to true to enable WhatsApp messaging
- **WhatsAppSenderPhoneNumber**: Your business phone number (e.g., +966501234567)
- **WhatsAppAccessToken**: The permanent access token from Facebook
- **WhatsAppApiVersion**: API version (default: v18.0)
- **WhatsAppPhoneNumberId**: Phone Number ID from Facebook
- **WhatsAppBusinessAccountId**: Business Account ID

### 3. Webhook Setup (Optional but Recommended)

For receiving messages and delivery confirmations:

1. Set up a webhook endpoint in your application
2. Configure the webhook URL in Facebook Developers
3. Verify webhook with the provided verify token

## API Endpoints Used

### Send Message
POST https://graph.facebook.com/{api-version}/{phone-number-id}/messages

Headers:
- Authorization: Bearer {access-token}
- Content-Type: application/json

Body:
{
  "messaging_product": "whatsapp",
  "to": "{recipient-phone-number}",
  "type": "text",
  "text": {
    "body": "{message-content}"
  }
}

### Check Contact
POST https://graph.facebook.com/{api-version}/{phone-number-id}/contacts

## Phone Number Formatting

The system automatically formats phone numbers:
- Saudi numbers: 05xxxxxxxx → +9665xxxxxxxx
- International: Ensures +country-code format
- Removes spaces, dashes, and other non-numeric characters

## Error Handling

Common HTTP status codes:
- 200: Success
- 400: Bad Request (invalid phone number, etc.)
- 401: Unauthorized (invalid token)
- 403: Forbidden (insufficient permissions)
- 429: Rate limited

## Rate Limits

WhatsApp Business API has rate limits:
- Messages: 250 messages per hour per phone number
- Templates: Different limits for authentication vs marketing templates

## Template Messages

For marketing/business messages, you need pre-approved templates:
1. Create templates in WhatsApp Manager
2. Get them approved by WhatsApp
3. Use template names in your API calls

## Testing

1. Use test phone numbers registered with your WhatsApp Business Account
2. Monitor API responses and logs
3. Check message delivery status

## Security Best Practices

1. Store access tokens securely (encrypted in database)
2. Rotate tokens periodically
3. Use HTTPS for all API calls
4. Validate phone numbers before sending
5. Log all message activities for compliance

## Troubleshooting

### Common Issues:

1. **"Invalid parameter"**: Check phone number format
2. **"Access token expired"**: Refresh or regenerate token
3. **"Rate limit exceeded"**: Wait before sending more messages
4. **"Template not found"**: Ensure template is approved

### Debug Steps:

1. Check API credentials in site settings
2. Verify phone number format
3. Test API calls manually using Postman
4. Check application logs for detailed error messages

## Support

For WhatsApp Business API support:
- WhatsApp Business API Documentation: https://developers.facebook.com/docs/whatsapp/
- Facebook Developers Support
- Meta Business Help Center

---

Note: This integration requires a verified WhatsApp Business Account and API access
from Meta. The setup process can take several days to weeks for approval.
*/