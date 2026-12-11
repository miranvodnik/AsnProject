//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule static-constructor-modifiers
	//

	[DataContract]
	public class	static_constructor_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule static-constructor-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule static-constructor-modifiers
		{
			g_static_constructor_modifiers_1 = 1,	// static

			g_static_constructor_modifiers_2 = 2,	// static extern unsafe-modifier-optional

			g_static_constructor_modifiers_3 = 3,	// static unsafe-modifier extern-optional

			g_static_constructor_modifiers_4 = 4,	// extern static unsafe-modifier-optional

			g_static_constructor_modifiers_5 = 5,	// extern unsafe-modifier static

			g_static_constructor_modifiers_6 = 6,	// unsafe-modifier static extern-optional

			g_static_constructor_modifiers_7 = 7,	// unsafe-modifier extern static

		};
		#endregion
		#region production markers associated with the syntax rule static-constructor-modifiers

		// markers associated with production: static-constructor-modifiers -> static

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: static-constructor-modifiers -> static extern unsafe-modifier-optional

		public enum production_marker_2 : ushort
		{
			m_unsafe_modifier_optional,
			final
		};

		// markers associated with production: static-constructor-modifiers -> static unsafe-modifier extern-optional

		public enum production_marker_3 : ushort
		{
			m_unsafe_modifier,
			m_extern_optional,
			final
		};

		// markers associated with production: static-constructor-modifiers -> extern static unsafe-modifier-optional

		public enum production_marker_4 : ushort
		{
			m_unsafe_modifier_optional,
			final
		};

		// markers associated with production: static-constructor-modifiers -> extern unsafe-modifier static

		public enum production_marker_5 : ushort
		{
			m_unsafe_modifier,
			final
		};

		// markers associated with production: static-constructor-modifiers -> unsafe-modifier static extern-optional

		public enum production_marker_6 : ushort
		{
			m_unsafe_modifier,
			m_extern_optional,
			final
		};

		// markers associated with production: static-constructor-modifiers -> unsafe-modifier extern static

		public enum production_marker_7 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule static-constructor-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule static-constructor-modifiers

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> static

		//

		public static_constructor_modifiers (SyntaxTreeToken p_token) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) production_kind.g_static_constructor_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_static = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> static extern unsafe-modifier-optional

		// static-constructor-modifiers -> extern static unsafe-modifier-optional

		//

		public static_constructor_modifiers (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unsafe_modifier_optional p_unsafe_modifier_optional, int kind) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_static_constructor_modifiers_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_static = p_token;
				children[1] = m_extern = p_token_1;
				children[2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
				break;
			case production_kind.g_static_constructor_modifiers_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_extern = p_token;
				children[1] = m_static = p_token_1;
				children[2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
				break;
			default:
				{
					string[] args = new string[] { "static_constructor_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> static unsafe-modifier extern-optional

		//

		public static_constructor_modifiers (SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) production_kind.g_static_constructor_modifiers_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_static = p_token;
			children[1] = m_unsafe_modifier = p_unsafe_modifier;
			children[2] = m_extern_optional = p_extern_optional;
		}

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> extern unsafe-modifier static

		//

		public static_constructor_modifiers (SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) production_kind.g_static_constructor_modifiers_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_extern = p_token;
			children[1] = m_unsafe_modifier = p_unsafe_modifier;
			children[2] = m_static = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> unsafe-modifier static extern-optional

		//

		public static_constructor_modifiers (unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, extern_optional p_extern_optional) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) production_kind.g_static_constructor_modifiers_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
			children[1] = m_static = p_token;
			children[2] = m_extern_optional = p_extern_optional;
		}

		//
		// Constructor associated with the following production(s)
		// static-constructor-modifiers -> unsafe-modifier extern static

		//

		public static_constructor_modifiers (unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._static_constructor_modifiers_ID, (uint) production_kind.g_static_constructor_modifiers_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
			children[1] = m_extern = p_token;
			children[2] = m_static = p_token_1;
		}

		public static_constructor_modifiers () { }

		// Copy constructor

		public static_constructor_modifiers (static_constructor_modifiers p_static_constructor_modifiers) : base (p_static_constructor_modifiers.id, p_static_constructor_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_static_constructor_modifiers.appInfo;
			switch ((production_kind) p_static_constructor_modifiers.kind)
			{
				case production_kind.g_static_constructor_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					if ((children [1] = m_extern = (p_static_constructor_modifiers.m_extern != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_extern) : null) != null) m_extern.parent = this;
					if ((children [2] = m_unsafe_modifier_optional = (p_static_constructor_modifiers.m_unsafe_modifier_optional != null) ? new unsafe_modifier_optional (p_static_constructor_modifiers.m_unsafe_modifier_optional) : null) != null) m_unsafe_modifier_optional.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_extern = (p_static_constructor_modifiers.m_extern != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_extern) : null) != null) m_extern.parent = this;
					if ((children [1] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					if ((children [2] = m_unsafe_modifier_optional = (p_static_constructor_modifiers.m_unsafe_modifier_optional != null) ? new unsafe_modifier_optional (p_static_constructor_modifiers.m_unsafe_modifier_optional) : null) != null) m_unsafe_modifier_optional.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					if ((children [1] = m_unsafe_modifier = (p_static_constructor_modifiers.m_unsafe_modifier != null) ? new unsafe_modifier (p_static_constructor_modifiers.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					if ((children [2] = m_extern_optional = (p_static_constructor_modifiers.m_extern_optional != null) ? new extern_optional (p_static_constructor_modifiers.m_extern_optional) : null) != null) m_extern_optional.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_extern = (p_static_constructor_modifiers.m_extern != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_extern) : null) != null) m_extern.parent = this;
					if ((children [1] = m_unsafe_modifier = (p_static_constructor_modifiers.m_unsafe_modifier != null) ? new unsafe_modifier (p_static_constructor_modifiers.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					if ((children [2] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_unsafe_modifier = (p_static_constructor_modifiers.m_unsafe_modifier != null) ? new unsafe_modifier (p_static_constructor_modifiers.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					if ((children [1] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					if ((children [2] = m_extern_optional = (p_static_constructor_modifiers.m_extern_optional != null) ? new extern_optional (p_static_constructor_modifiers.m_extern_optional) : null) != null) m_extern_optional.parent = this;
					break;
				case production_kind.g_static_constructor_modifiers_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_unsafe_modifier = (p_static_constructor_modifiers.m_unsafe_modifier != null) ? new unsafe_modifier (p_static_constructor_modifiers.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					if ((children [1] = m_extern = (p_static_constructor_modifiers.m_extern != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_extern) : null) != null) m_extern.parent = this;
					if ((children [2] = m_static = (p_static_constructor_modifiers.m_static != null) ? new SyntaxTreeToken (p_static_constructor_modifiers.m_static) : null) != null) m_static.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "static_constructor_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new static_constructor_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_static?.Dispose ();
			m_extern?.Dispose ();
			m_unsafe_modifier_optional?.Dispose ();
			m_unsafe_modifier?.Dispose ();
			m_extern_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule static-constructor-modifiers

		// Content changing function(s) associated with production(s) of syntax rule static-constructor-modifiers

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> static

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_static = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> static extern unsafe-modifier-optional

		// static-constructor-modifiers -> extern static unsafe-modifier-optional

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unsafe_modifier_optional p_unsafe_modifier_optional, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_static_constructor_modifiers_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_static = p_token;
				children [1] = m_extern = p_token_1;
				children [2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
				break;
			case production_kind.g_static_constructor_modifiers_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_extern = p_token;
				children [1] = m_static = p_token_1;
				children [2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
				break;
			default:
				{
					string[] args = new string[] { "static_constructor_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> static unsafe-modifier extern-optional

		//

		public void change(SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_modifiers_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_static = p_token;
			children [1] = m_unsafe_modifier = p_unsafe_modifier;
			children [2] = m_extern_optional = p_extern_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> extern unsafe-modifier static

		//

		public void change(SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_modifiers_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_extern = p_token;
			children [1] = m_unsafe_modifier = p_unsafe_modifier;
			children [2] = m_static = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> unsafe-modifier static extern-optional

		//

		public void change(unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, extern_optional p_extern_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_modifiers_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			children [1] = m_static = p_token;
			children [2] = m_extern_optional = p_extern_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// static-constructor-modifiers -> unsafe-modifier extern static

		//

		public void change(unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_modifiers_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			children [1] = m_extern = p_token;
			children [2] = m_static = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule static-constructor-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_unsafe_modifier_optional != null) && m_unsafe_modifier_optional.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				(m_extern_optional != null) && m_extern_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule static-constructor-modifiers

		//
		// emit production tree node associated with any production of syntax rule static-constructor-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_static_constructor_modifiers_1:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static

					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_2:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static extern unsafe-modifier-optional

					s += m_static.Emit (depth - 1);
					s += " ";
					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier_optional.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_3:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static unsafe-modifier extern-optional

					s += m_static.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier.Emit (depth - 1);
					s += " ";
					s += m_extern_optional.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_4:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: extern static unsafe-modifier-optional

					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_static.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier_optional.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_5:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: extern unsafe-modifier static

					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier.Emit (depth - 1);
					s += " ";
					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_6:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier static extern-optional

					s += m_unsafe_modifier.Emit (depth - 1);
					s += " ";
					s += m_static.Emit (depth - 1);
					s += " ";
					s += m_extern_optional.Emit (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_7:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier extern static

					s += m_unsafe_modifier.Emit (depth - 1);
					s += " ";
					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_static.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule static-constructor-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "static_constructor_modifiers (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_static_constructor_modifiers_1:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static

					s += "static";
				break;
				case production_kind.g_static_constructor_modifiers_2:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static extern unsafe-modifier-optional

					s += "static";
					s += ' ';
					s += "extern";
					s += ' ';
					s += m_unsafe_modifier_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_3:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: static unsafe-modifier extern-optional

					s += "static";
					s += ' ';
					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_extern_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_4:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: extern static unsafe-modifier-optional

					s += "extern";
					s += ' ';
					s += "static";
					s += ' ';
					s += m_unsafe_modifier_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_5:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: extern unsafe-modifier static

					s += "extern";
					s += ' ';
					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "static";
				break;
				case production_kind.g_static_constructor_modifiers_6:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier static extern-optional

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "static";
					s += ' ';
					s += m_extern_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_static_constructor_modifiers_7:
					// emit syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier extern static

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "extern";
					s += ' ';
					s += "static";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule static-constructor-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			static_constructor_modifiers.production_kind kind = (static_constructor_modifiers.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_1:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static

						m_static.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_2:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static extern unsafe-modifier-optional

						m_static.Visit (visitor, appData);
						m_extern.Visit (visitor, appData);
						m_unsafe_modifier_optional.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_3:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static unsafe-modifier extern-optional

						m_static.Visit (visitor, appData);
						m_unsafe_modifier.Visit (visitor, appData);
						m_extern_optional.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_4:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern static unsafe-modifier-optional

						m_extern.Visit (visitor, appData);
						m_static.Visit (visitor, appData);
						m_unsafe_modifier_optional.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_5:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern unsafe-modifier static

						m_extern.Visit (visitor, appData);
						m_unsafe_modifier.Visit (visitor, appData);
						m_static.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_6:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier static extern-optional

						m_unsafe_modifier.Visit (visitor, appData);
						m_static.Visit (visitor, appData);
						m_extern_optional.Visit (visitor, appData);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_7:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier extern static

						m_unsafe_modifier.Visit (visitor, appData);
						m_extern.Visit (visitor, appData);
						m_static.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_static?.reparent (this);
			m_extern?.reparent (this);
			m_unsafe_modifier_optional?.reparent (this);
			m_unsafe_modifier?.reparent (this);
			m_extern_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule static-constructor-modifiers
		//

		public void _init ()
		{
			m_static = null;
			m_extern = null;
			m_unsafe_modifier_optional = null;
			m_unsafe_modifier = null;
			m_extern_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule static-constructor-modifiers

		// counter of all nodes associated with syntax rule static-constructor-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule static-constructor-modifiers
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_unsafe_modifier_optional")] public unsafe_modifier_optional m_unsafe_modifier_optional { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		[DataMember (Name = "m_extern_optional")] public extern_optional m_extern_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule static-constructor-modifiers

		// delegate function (callback) prototype associated with syntax rule static-constructor-modifiers
		public delegate bool static_constructor_modifiers_Callback (SyntaxTreeCallbackReason reason, static_constructor_modifiers.production_kind kind, static_constructor_modifiers p_static_constructor_modifiers);

		// event associated with syntax rule static-constructor-modifiers
		public event static_constructor_modifiers_Callback static_constructor_modifiers_Event;

		// event trigger associated with syntax rule static-constructor-modifiers
		public bool Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason reason, static_constructor_modifiers.production_kind kind, static_constructor_modifiers p_static_constructor_modifiers)
		{
			bool? status = static_constructor_modifiers_Event?.Invoke (reason, kind, p_static_constructor_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule static-constructor-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-modifiers
		//

		public void Traverse (static_constructor_modifiers p_static_constructor_modifiers)
		{
			if (p_static_constructor_modifiers.isLocked())
				return;
			p_static_constructor_modifiers.dolock();
			static_constructor_modifiers.production_kind kind = (static_constructor_modifiers.production_kind) p_static_constructor_modifiers.kind;
			p_static_constructor_modifiers.turn_reset ();
			if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_static_constructor_modifiers))
			switch (kind)
			{
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_1:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static

				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_2:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static extern unsafe-modifier-optional

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier_optional);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_3:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static unsafe-modifier extern-optional

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier);
					p_static_constructor_modifiers.turn_inc ();
					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_extern_optional);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_4:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern static unsafe-modifier-optional

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier_optional);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_5:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern unsafe-modifier static

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_6:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier static extern-optional

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier);
					p_static_constructor_modifiers.turn_inc ();
					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_extern_optional);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_7:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier extern static

					if (Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers))
						Traverse (p_static_constructor_modifiers.m_unsafe_modifier);
					p_static_constructor_modifiers.turn_inc ();
					Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_modifiers);
				break;
			}
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_static_constructor_modifiers);
			p_static_constructor_modifiers.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-modifiers
		//

		public void TraverseCommon (static_constructor_modifiers p_static_constructor_modifiers)
		{
			static_constructor_modifiers.production_kind kind = (static_constructor_modifiers.production_kind) p_static_constructor_modifiers.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_static_constructor_modifiers))
			switch (kind)
			{
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_1:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static

						TraverseCommon (p_static_constructor_modifiers.m_static);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_2:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static extern unsafe-modifier-optional

						TraverseCommon (p_static_constructor_modifiers.m_static);
						TraverseCommon (p_static_constructor_modifiers.m_extern);
						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier_optional);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_3:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: static unsafe-modifier extern-optional

						TraverseCommon (p_static_constructor_modifiers.m_static);
						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier);
						TraverseCommon (p_static_constructor_modifiers.m_extern_optional);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_4:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern static unsafe-modifier-optional

						TraverseCommon (p_static_constructor_modifiers.m_extern);
						TraverseCommon (p_static_constructor_modifiers.m_static);
						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier_optional);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_5:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: extern unsafe-modifier static

						TraverseCommon (p_static_constructor_modifiers.m_extern);
						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier);
						TraverseCommon (p_static_constructor_modifiers.m_static);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_6:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier static extern-optional

						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier);
						TraverseCommon (p_static_constructor_modifiers.m_static);
						TraverseCommon (p_static_constructor_modifiers.m_extern_optional);
				break;
				case static_constructor_modifiers.production_kind.g_static_constructor_modifiers_7:
					// traverse syntax tree node associated with production
					// static-constructor-modifiers: unsafe-modifier extern static

						TraverseCommon (p_static_constructor_modifiers.m_unsafe_modifier);
						TraverseCommon (p_static_constructor_modifiers.m_extern);
						TraverseCommon (p_static_constructor_modifiers.m_static);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_static_constructor_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule static-constructor-modifiers

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: static

		//

		public static_constructor_modifiers static_constructor_modifiers_1 (SyntaxTreeToken p_token)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_token);
			p_token.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_1, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: static extern unsafe-modifier-optional

		//

		public static_constructor_modifiers static_constructor_modifiers_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unsafe_modifier_optional p_unsafe_modifier_optional)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_token, p_token_1, p_unsafe_modifier_optional, 2);
			p_token.parent = p_static_constructor_modifiers_ref;
			p_token_1.parent = p_static_constructor_modifiers_ref;
			p_unsafe_modifier_optional.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_2, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: static unsafe-modifier extern-optional

		//

		public static_constructor_modifiers static_constructor_modifiers_3 (SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_token, p_unsafe_modifier, p_extern_optional);
			p_token.parent = p_static_constructor_modifiers_ref;
			p_unsafe_modifier.parent = p_static_constructor_modifiers_ref;
			p_extern_optional.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_3, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: extern static unsafe-modifier-optional

		//

		public static_constructor_modifiers static_constructor_modifiers_4 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unsafe_modifier_optional p_unsafe_modifier_optional)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_token, p_token_1, p_unsafe_modifier_optional, 4);
			p_token.parent = p_static_constructor_modifiers_ref;
			p_token_1.parent = p_static_constructor_modifiers_ref;
			p_unsafe_modifier_optional.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_4, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: extern unsafe-modifier static

		//

		public static_constructor_modifiers static_constructor_modifiers_5 (SyntaxTreeToken p_token, unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token_1)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_token, p_unsafe_modifier, p_token_1);
			p_token.parent = p_static_constructor_modifiers_ref;
			p_unsafe_modifier.parent = p_static_constructor_modifiers_ref;
			p_token_1.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_5, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: unsafe-modifier static extern-optional

		//

		public static_constructor_modifiers static_constructor_modifiers_6 (unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, extern_optional p_extern_optional)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_unsafe_modifier, p_token, p_extern_optional);
			p_unsafe_modifier.parent = p_static_constructor_modifiers_ref;
			p_token.parent = p_static_constructor_modifiers_ref;
			p_extern_optional.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_6, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// static-constructor-modifiers: unsafe-modifier extern static

		//

		public static_constructor_modifiers static_constructor_modifiers_7 (unsafe_modifier p_unsafe_modifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			static_constructor_modifiers p_static_constructor_modifiers_ref = new static_constructor_modifiers(p_unsafe_modifier, p_token, p_token_1);
			p_unsafe_modifier.parent = p_static_constructor_modifiers_ref;
			p_token.parent = p_static_constructor_modifiers_ref;
			p_token_1.parent = p_static_constructor_modifiers_ref;
			Raise_static_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_modifiers.production_kind.g_static_constructor_modifiers_7, p_static_constructor_modifiers_ref);
			return p_static_constructor_modifiers_ref;
		}
		#endregion
	};
}
