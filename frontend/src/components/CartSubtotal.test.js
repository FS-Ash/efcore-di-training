import { mount, enableAutoUnmount } from '@vue/test-utils';
import { describe, it, expect, afterEach } from 'vitest';
import { nextTick } from 'vue';
import CartSubtotal from './CartSubtotal.vue';

enableAutoUnmount(afterEach);

describe('CartSubtotal', () => {
    it('displays zero when the cart is empty', () => {
        const wrapper = mount(CartSubtotal);

        expect(wrapper.text()).toBe('Subtotal: 0.00');
    });

    it('updates the subtotal when an item is added', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 200.00');
    });

    it('updates the subtotal when an item quantity changes', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 200.00');

        wrapper.vm.updateQuantity(0, 3);

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 300.00');
    });

    it('updates the subtotal when an item is removed', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 4
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 600.00');

        wrapper.vm.removeLine(0);

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 400.00');
    });

    it('accumulates the subtotal across multiple items', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 200.00');

        wrapper.vm.addLine({
            unitPrice: 50,
            quantity: 3
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 350.00');
    });

    it('displays zero when the last item is removed', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 200.00');

        wrapper.vm.removeLine(0);

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 0.00');
    });

    it('updates the subtotal when an item quantity becomes zero', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 100,
            quantity: 2
        });

        wrapper.vm.addLine({
            unitPrice: 50,
            quantity: 3
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 350.00');

        wrapper.vm.updateQuantity(0, 0);

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 150.00');
    });

    it('displays fractional monetary values to two decimal places', async () => {
        const wrapper = mount(CartSubtotal);

        wrapper.vm.addLine({
            unitPrice: 19.99,
            quantity: 3
        });

        await nextTick();

        expect(wrapper.text()).toBe('Subtotal: 59.97');
    });
});