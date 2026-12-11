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
	// class associated with syntax rule literal
	//

	[DataContract]
	public class	literal : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule literal
		public enum production_kind : ushort	// enumerated production(s) of syntax rule literal
		{
			g_literal_1 = 1,	// boolean-literal

			g_literal_2 = 2,	// integer-literal

			g_literal_3 = 3,	// real-literal

			g_literal_4 = 4,	// character-literal

			g_literal_5 = 5,	// string-literal

			g_literal_6 = 6,	// null-literal

		};
		#endregion
		#region production markers associated with the syntax rule literal

		// markers associated with production: literal -> boolean-literal

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: literal -> integer-literal

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: literal -> real-literal

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: literal -> character-literal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: literal -> string-literal

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: literal -> null-literal

		public enum production_marker_6 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule literal

		// Constructor declaration(s) associated with production(s) of syntax rule literal

		//
		// Constructor associated with the following production(s)
		// literal -> boolean-literal

		// literal -> integer-literal

		// literal -> real-literal

		// literal -> character-literal

		// literal -> string-literal

		// literal -> null-literal

		//

		public literal (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._literal_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_literal_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_boolean_literal = p_token;
				break;
			case production_kind.g_literal_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_integer_literal = p_token;
				break;
			case production_kind.g_literal_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_real_literal = p_token;
				break;
			case production_kind.g_literal_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_character_literal = p_token;
				break;
			case production_kind.g_literal_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_string_literal = p_token;
				break;
			case production_kind.g_literal_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_null_literal = p_token;
				break;
			default:
				{
					string[] args = new string[] { "literal" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public literal () { }

		// Copy constructor

		public literal (literal p_literal) : base (p_literal.id, p_literal.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_literal.appInfo;
			switch ((production_kind) p_literal.kind)
			{
				case production_kind.g_literal_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_boolean_literal = (p_literal.m_boolean_literal != null) ? new SyntaxTreeToken (p_literal.m_boolean_literal) : null) != null) m_boolean_literal.parent = this;
					break;
				case production_kind.g_literal_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_integer_literal = (p_literal.m_integer_literal != null) ? new SyntaxTreeToken (p_literal.m_integer_literal) : null) != null) m_integer_literal.parent = this;
					break;
				case production_kind.g_literal_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_real_literal = (p_literal.m_real_literal != null) ? new SyntaxTreeToken (p_literal.m_real_literal) : null) != null) m_real_literal.parent = this;
					break;
				case production_kind.g_literal_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_character_literal = (p_literal.m_character_literal != null) ? new SyntaxTreeToken (p_literal.m_character_literal) : null) != null) m_character_literal.parent = this;
					break;
				case production_kind.g_literal_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_string_literal = (p_literal.m_string_literal != null) ? new SyntaxTreeToken (p_literal.m_string_literal) : null) != null) m_string_literal.parent = this;
					break;
				case production_kind.g_literal_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_literal = (p_literal.m_null_literal != null) ? new SyntaxTreeToken (p_literal.m_null_literal) : null) != null) m_null_literal.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "literal" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new literal (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_boolean_literal?.Dispose ();
			m_integer_literal?.Dispose ();
			m_real_literal?.Dispose ();
			m_character_literal?.Dispose ();
			m_string_literal?.Dispose ();
			m_null_literal?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule literal

		// Content changing function(s) associated with production(s) of syntax rule literal

		//
		// Content changing function associated with following production(s)
		// literal -> boolean-literal

		// literal -> integer-literal

		// literal -> real-literal

		// literal -> character-literal

		// literal -> string-literal

		// literal -> null-literal

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_literal_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_boolean_literal = p_token;
				break;
			case production_kind.g_literal_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_integer_literal = p_token;
				break;
			case production_kind.g_literal_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_real_literal = p_token;
				break;
			case production_kind.g_literal_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_character_literal = p_token;
				break;
			case production_kind.g_literal_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_string_literal = p_token;
				break;
			case production_kind.g_literal_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_null_literal = p_token;
				break;
			default:
				{
					string[] args = new string[] { "literal" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule literal
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_boolean_literal != null) && m_boolean_literal.checkInclusion (element) ||
				(m_integer_literal != null) && m_integer_literal.checkInclusion (element) ||
				(m_real_literal != null) && m_real_literal.checkInclusion (element) ||
				(m_character_literal != null) && m_character_literal.checkInclusion (element) ||
				(m_string_literal != null) && m_string_literal.checkInclusion (element) ||
				(m_null_literal != null) && m_null_literal.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule literal

		//
		// emit production tree node associated with any production of syntax rule literal
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_literal_1:
					// emit syntax tree node associated with production
					// literal: boolean-literal

					s += m_boolean_literal.Emit (depth - 1);
				break;
				case production_kind.g_literal_2:
					// emit syntax tree node associated with production
					// literal: integer-literal

					s += m_integer_literal.Emit (depth - 1);
				break;
				case production_kind.g_literal_3:
					// emit syntax tree node associated with production
					// literal: real-literal

					s += m_real_literal.Emit (depth - 1);
				break;
				case production_kind.g_literal_4:
					// emit syntax tree node associated with production
					// literal: character-literal

					s += m_character_literal.Emit (depth - 1);
				break;
				case production_kind.g_literal_5:
					// emit syntax tree node associated with production
					// literal: string-literal

					s += m_string_literal.Emit (depth - 1);
				break;
				case production_kind.g_literal_6:
					// emit syntax tree node associated with production
					// literal: null-literal

					s += m_null_literal.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule literal
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "literal (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_literal_1:
					// emit syntax tree node associated with production
					// literal: boolean-literal

					s += "boolean_literal";
				break;
				case production_kind.g_literal_2:
					// emit syntax tree node associated with production
					// literal: integer-literal

					s += "integer_literal";
				break;
				case production_kind.g_literal_3:
					// emit syntax tree node associated with production
					// literal: real-literal

					s += "real_literal";
				break;
				case production_kind.g_literal_4:
					// emit syntax tree node associated with production
					// literal: character-literal

					s += "character_literal";
				break;
				case production_kind.g_literal_5:
					// emit syntax tree node associated with production
					// literal: string-literal

					s += "string_literal";
				break;
				case production_kind.g_literal_6:
					// emit syntax tree node associated with production
					// literal: null-literal

					s += "null_literal";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule literal

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule literal with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			literal.production_kind kind = (literal.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case literal.production_kind.g_literal_1:
					// traverse syntax tree node associated with production
					// literal: boolean-literal

						m_boolean_literal.Visit (visitor, appData);
				break;
				case literal.production_kind.g_literal_2:
					// traverse syntax tree node associated with production
					// literal: integer-literal

						m_integer_literal.Visit (visitor, appData);
				break;
				case literal.production_kind.g_literal_3:
					// traverse syntax tree node associated with production
					// literal: real-literal

						m_real_literal.Visit (visitor, appData);
				break;
				case literal.production_kind.g_literal_4:
					// traverse syntax tree node associated with production
					// literal: character-literal

						m_character_literal.Visit (visitor, appData);
				break;
				case literal.production_kind.g_literal_5:
					// traverse syntax tree node associated with production
					// literal: string-literal

						m_string_literal.Visit (visitor, appData);
				break;
				case literal.production_kind.g_literal_6:
					// traverse syntax tree node associated with production
					// literal: null-literal

						m_null_literal.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_boolean_literal?.reparent (this);
			m_integer_literal?.reparent (this);
			m_real_literal?.reparent (this);
			m_character_literal?.reparent (this);
			m_string_literal?.reparent (this);
			m_null_literal?.reparent (this);
		}

		//
		// initialize object associated with syntax rule literal
		//

		public void _init ()
		{
			m_boolean_literal = null;
			m_integer_literal = null;
			m_real_literal = null;
			m_character_literal = null;
			m_string_literal = null;
			m_null_literal = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule literal

		// counter of all nodes associated with syntax rule literal
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule literal
		[DataMember (Name = "m_boolean_literal")] public SyntaxTreeToken m_boolean_literal { get; private set; }
		[DataMember (Name = "m_integer_literal")] public SyntaxTreeToken m_integer_literal { get; private set; }
		[DataMember (Name = "m_real_literal")] public SyntaxTreeToken m_real_literal { get; private set; }
		[DataMember (Name = "m_character_literal")] public SyntaxTreeToken m_character_literal { get; private set; }
		[DataMember (Name = "m_string_literal")] public SyntaxTreeToken m_string_literal { get; private set; }
		[DataMember (Name = "m_null_literal")] public SyntaxTreeToken m_null_literal { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule literal

		// delegate function (callback) prototype associated with syntax rule literal
		public delegate bool literal_Callback (SyntaxTreeCallbackReason reason, literal.production_kind kind, literal p_literal);

		// event associated with syntax rule literal
		public event literal_Callback literal_Event;

		// event trigger associated with syntax rule literal
		public bool Raise_literal_Event (SyntaxTreeCallbackReason reason, literal.production_kind kind, literal p_literal)
		{
			bool? status = literal_Event?.Invoke (reason, kind, p_literal);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule literal
		//
		// traverse syntax tree node associated with any production of syntax rule literal
		//

		public void Traverse (literal p_literal)
		{
			if (p_literal.isLocked())
				return;
			p_literal.dolock();
			literal.production_kind kind = (literal.production_kind) p_literal.kind;
			p_literal.turn_reset ();
			if (Raise_literal_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_literal))
			switch (kind)
			{
				case literal.production_kind.g_literal_1:
					// traverse syntax tree node associated with production
					// literal: boolean-literal

				break;
				case literal.production_kind.g_literal_2:
					// traverse syntax tree node associated with production
					// literal: integer-literal

				break;
				case literal.production_kind.g_literal_3:
					// traverse syntax tree node associated with production
					// literal: real-literal

				break;
				case literal.production_kind.g_literal_4:
					// traverse syntax tree node associated with production
					// literal: character-literal

				break;
				case literal.production_kind.g_literal_5:
					// traverse syntax tree node associated with production
					// literal: string-literal

				break;
				case literal.production_kind.g_literal_6:
					// traverse syntax tree node associated with production
					// literal: null-literal

				break;
			}
			Raise_literal_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_literal);
			p_literal.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule literal
		//

		public void TraverseCommon (literal p_literal)
		{
			literal.production_kind kind = (literal.production_kind) p_literal.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_literal))
			switch (kind)
			{
				case literal.production_kind.g_literal_1:
					// traverse syntax tree node associated with production
					// literal: boolean-literal

						TraverseCommon (p_literal.m_boolean_literal);
				break;
				case literal.production_kind.g_literal_2:
					// traverse syntax tree node associated with production
					// literal: integer-literal

						TraverseCommon (p_literal.m_integer_literal);
				break;
				case literal.production_kind.g_literal_3:
					// traverse syntax tree node associated with production
					// literal: real-literal

						TraverseCommon (p_literal.m_real_literal);
				break;
				case literal.production_kind.g_literal_4:
					// traverse syntax tree node associated with production
					// literal: character-literal

						TraverseCommon (p_literal.m_character_literal);
				break;
				case literal.production_kind.g_literal_5:
					// traverse syntax tree node associated with production
					// literal: string-literal

						TraverseCommon (p_literal.m_string_literal);
				break;
				case literal.production_kind.g_literal_6:
					// traverse syntax tree node associated with production
					// literal: null-literal

						TraverseCommon (p_literal.m_null_literal);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_literal);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule literal

		//
		// create syntax tree node associated with production
		// literal: boolean-literal

		//

		public literal literal_1 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 1);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_1, p_literal_ref);
			return p_literal_ref;
		}

		//
		// create syntax tree node associated with production
		// literal: integer-literal

		//

		public literal literal_2 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 2);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_2, p_literal_ref);
			return p_literal_ref;
		}

		//
		// create syntax tree node associated with production
		// literal: real-literal

		//

		public literal literal_3 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 3);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_3, p_literal_ref);
			return p_literal_ref;
		}

		//
		// create syntax tree node associated with production
		// literal: character-literal

		//

		public literal literal_4 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 4);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_4, p_literal_ref);
			return p_literal_ref;
		}

		//
		// create syntax tree node associated with production
		// literal: string-literal

		//

		public literal literal_5 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 5);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_5, p_literal_ref);
			return p_literal_ref;
		}

		//
		// create syntax tree node associated with production
		// literal: null-literal

		//

		public literal literal_6 (SyntaxTreeToken p_token)
		{
			literal p_literal_ref = new literal(p_token, 6);
			p_token.parent = p_literal_ref;
			Raise_literal_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, literal.production_kind.g_literal_6, p_literal_ref);
			return p_literal_ref;
		}
		#endregion
	};
}
