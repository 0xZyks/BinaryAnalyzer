/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   metadata.rs                                        :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 22:05:41 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 23:54:56 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::core::{
    part::{
        Part,
        parse_part,
    },
};

pub struct Metadata {
    pub root: Part,
    pub root_tail: Part,
    pub stream: Part,
}

impl Metadata {
}
