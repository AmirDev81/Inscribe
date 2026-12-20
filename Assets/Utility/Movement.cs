using UnityEngine;

namespace Inscribe.Utility
{
    public class Movement
    {
        public void HorizontalMovement(Rigidbody2D rb, float acc, float dcc, float MaxSpeed)
        {
            float movement = Input.GetAxisRaw("Horizontal");
            if (movement != 0)
            {
                rb.linearVelocityX += movement * acc * Time.deltaTime;
                rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -MaxSpeed, MaxSpeed);
            }
            else
            {
                if (rb.linearVelocityX != 0)
                {
                    rb.linearVelocityX += -Mathf.Sign(rb.linearVelocityX) * dcc * Time.deltaTime;
                    if (rb.linearVelocityX > 0)
                    {
                        rb.linearVelocityX = Mathf.Max(rb.linearVelocityX, 0);
                    }
                    else
                    {
                        rb.linearVelocityX = Mathf.Min(rb.linearVelocityX, 0);
                    }
                }
                else
                {
                    rb.linearVelocityX = 0;
                }
            }
        }

        public void HorizontalMovementRaw(Rigidbody2D rb, float Speed)
        {
            float movement = Input.GetAxisRaw("Horizontal");
            rb.linearVelocityX = 100 * movement * Speed * Time.deltaTime;
        }

        public void MovementRaw(Rigidbody2D rb, float Speed)
        {
            Vector2 movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            rb.linearVelocity = 100 * movement * Speed * Time.deltaTime;
        }
    }
}