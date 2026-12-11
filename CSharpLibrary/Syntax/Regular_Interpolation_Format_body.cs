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
	// class associated with syntax rule Regular-Interpolation-Format-body
	//

	[DataContract]
	public class	Regular_Interpolation_Format_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Regular-Interpolation-Format-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Regular-Interpolation-Format-body
		{
			g_Regular_Interpolation_Format_body_1 = 1,	// interpolated-regular-string-elements

			g_Regular_Interpolation_Format_body_2 = 2,	// literal

			g_Regular_Interpolation_Format_body_3 = 3,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule Regular-Interpolation-Format-body

		// markers associated with production: Regular-Interpolation-Format-body -> interpolated-regular-string-elements

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: Regular-Interpolation-Format-body -> literal

		public enum production_marker_2 : ushort
		{
			m_literal,
			final
		};

		// markers associated with production: Regular-Interpolation-Format-body -> identifier

		public enum production_marker_3 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Regular-Interpolation-Format-body

		// Constructor declaration(s) associated with production(s) of syntax rule Regular-Interpolation-Format-body

		//
		// Constructor associated with the following production(s)
		// Regular-Interpolation-Format-body -> interpolated-regular-string-elements

		//

		public Regular_Interpolation_Format_body (SyntaxTreeToken p_token) : base ((uint) ProductionID._Regular_Interpolation_Format_body_ID, (uint) production_kind.g_Regular_Interpolation_Format_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolated_regular_string_elements = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// Regular-Interpolation-Format-body -> literal

		//

		public Regular_Interpolation_Format_body (literal p_literal) : base ((uint) ProductionID._Regular_Interpolation_Format_body_ID, (uint) production_kind.g_Regular_Interpolation_Format_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_literal = p_literal;
		}

		//
		// Constructor associated with the following production(s)
		// Regular-Interpolation-Format-body -> identifier

		//

		public Regular_Interpolation_Format_body (identifier p_identifier) : base ((uint) ProductionID._Regular_Interpolation_Format_body_ID, (uint) production_kind.g_Regular_Interpolation_Format_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public Regular_Interpolation_Format_body () { }

		// Copy constructor

		public Regular_Interpolation_Format_body (Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body) : base (p_Regular_Interpolation_Format_body.id, p_Regular_Interpolation_Format_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Regular_Interpolation_Format_body.appInfo;
			switch ((production_kind) p_Regular_Interpolation_Format_body.kind)
			{
				case production_kind.g_Regular_Interpolation_Format_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolated_regular_string_elements = (p_Regular_Interpolation_Format_body.m_interpolated_regular_string_elements != null) ? new SyntaxTreeToken (p_Regular_Interpolation_Format_body.m_interpolated_regular_string_elements) : null) != null) m_interpolated_regular_string_elements.parent = this;
					break;
				case production_kind.g_Regular_Interpolation_Format_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_literal = (p_Regular_Interpolation_Format_body.m_literal != null) ? new literal (p_Regular_Interpolation_Format_body.m_literal) : null) != null) m_literal.parent = this;
					break;
				case production_kind.g_Regular_Interpolation_Format_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_Regular_Interpolation_Format_body.m_identifier != null) ? new identifier (p_Regular_Interpolation_Format_body.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Regular_Interpolation_Format_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Regular_Interpolation_Format_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interpolated_regular_string_elements?.Dispose ();
			m_literal?.Dispose ();
			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Regular-Interpolation-Format-body

		// Content changing function(s) associated with production(s) of syntax rule Regular-Interpolation-Format-body

		//
		// Content changing function associated with following production(s)
		// Regular-Interpolation-Format-body -> interpolated-regular-string-elements

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_Regular_Interpolation_Format_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolated_regular_string_elements = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// Regular-Interpolation-Format-body -> literal

		//

		public void change(literal p_literal)
		{
			_init ();
			this.kind = (uint) production_kind.g_Regular_Interpolation_Format_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_literal = p_literal;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// Regular-Interpolation-Format-body -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_Regular_Interpolation_Format_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Regular-Interpolation-Format-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interpolated_regular_string_elements != null) && m_interpolated_regular_string_elements.checkInclusion (element) ||
				(m_literal != null) && m_literal.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Regular-Interpolation-Format-body

		//
		// emit production tree node associated with any production of syntax rule Regular-Interpolation-Format-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Regular_Interpolation_Format_body_1:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: interpolated-regular-string-elements

					s += m_interpolated_regular_string_elements.Emit (depth - 1);
				break;
				case production_kind.g_Regular_Interpolation_Format_body_2:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: literal

					s += m_literal.Emit (depth - 1);
				break;
				case production_kind.g_Regular_Interpolation_Format_body_3:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Regular-Interpolation-Format-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Regular_Interpolation_Format_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Regular_Interpolation_Format_body_1:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: interpolated-regular-string-elements

					s += "interpolated_regular_string_elements";
				break;
				case production_kind.g_Regular_Interpolation_Format_body_2:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: literal

					s += m_literal.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_Regular_Interpolation_Format_body_3:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format-body: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Regular-Interpolation-Format-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Regular_Interpolation_Format_body.production_kind kind = (Regular_Interpolation_Format_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: interpolated-regular-string-elements

						m_interpolated_regular_string_elements.Visit (visitor, appData);
				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_2:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: literal

						m_literal.Visit (visitor, appData);
				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_3:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interpolated_regular_string_elements?.reparent (this);
			m_literal?.reparent (this);
			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Regular-Interpolation-Format-body
		//

		public void _init ()
		{
			m_interpolated_regular_string_elements = null;
			m_literal = null;
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Regular-Interpolation-Format-body

		// counter of all nodes associated with syntax rule Regular-Interpolation-Format-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Regular-Interpolation-Format-body
		[DataMember (Name = "m_interpolated_regular_string_elements")] public SyntaxTreeToken m_interpolated_regular_string_elements { get; private set; }
		[DataMember (Name = "m_literal")] public literal m_literal { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Regular-Interpolation-Format-body

		// delegate function (callback) prototype associated with syntax rule Regular-Interpolation-Format-body
		public delegate bool Regular_Interpolation_Format_body_Callback (SyntaxTreeCallbackReason reason, Regular_Interpolation_Format_body.production_kind kind, Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body);

		// event associated with syntax rule Regular-Interpolation-Format-body
		public event Regular_Interpolation_Format_body_Callback Regular_Interpolation_Format_body_Event;

		// event trigger associated with syntax rule Regular-Interpolation-Format-body
		public bool Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason reason, Regular_Interpolation_Format_body.production_kind kind, Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body)
		{
			bool? status = Regular_Interpolation_Format_body_Event?.Invoke (reason, kind, p_Regular_Interpolation_Format_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Regular-Interpolation-Format-body
		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format-body
		//

		public void Traverse (Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body)
		{
			if (p_Regular_Interpolation_Format_body.isLocked())
				return;
			p_Regular_Interpolation_Format_body.dolock();
			Regular_Interpolation_Format_body.production_kind kind = (Regular_Interpolation_Format_body.production_kind) p_Regular_Interpolation_Format_body.kind;
			p_Regular_Interpolation_Format_body.turn_reset ();
			if (Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Regular_Interpolation_Format_body))
			switch (kind)
			{
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: interpolated-regular-string-elements

				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_2:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: literal

					if (Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format_body))
						Traverse (p_Regular_Interpolation_Format_body.m_literal);
					p_Regular_Interpolation_Format_body.turn_inc ();
					Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format_body);
				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_3:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: identifier

					if (Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format_body))
						Traverse (p_Regular_Interpolation_Format_body.m_identifier);
					p_Regular_Interpolation_Format_body.turn_inc ();
					Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format_body);
				break;
			}
			Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Regular_Interpolation_Format_body);
			p_Regular_Interpolation_Format_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format-body
		//

		public void TraverseCommon (Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body)
		{
			Regular_Interpolation_Format_body.production_kind kind = (Regular_Interpolation_Format_body.production_kind) p_Regular_Interpolation_Format_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Regular_Interpolation_Format_body))
			switch (kind)
			{
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: interpolated-regular-string-elements

						TraverseCommon (p_Regular_Interpolation_Format_body.m_interpolated_regular_string_elements);
				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_2:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: literal

						TraverseCommon (p_Regular_Interpolation_Format_body.m_literal);
				break;
				case Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_3:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format-body: identifier

						TraverseCommon (p_Regular_Interpolation_Format_body.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Regular_Interpolation_Format_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Regular-Interpolation-Format-body

		//
		// create syntax tree node associated with production
		// Regular-Interpolation-Format-body: interpolated-regular-string-elements

		//

		public Regular_Interpolation_Format_body Regular_Interpolation_Format_body_1 (SyntaxTreeToken p_token)
		{
			Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body_ref = new Regular_Interpolation_Format_body(p_token);
			p_token.parent = p_Regular_Interpolation_Format_body_ref;
			Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_1, p_Regular_Interpolation_Format_body_ref);
			return p_Regular_Interpolation_Format_body_ref;
		}

		//
		// create syntax tree node associated with production
		// Regular-Interpolation-Format-body: literal

		//

		public Regular_Interpolation_Format_body Regular_Interpolation_Format_body_2 (literal p_literal)
		{
			Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body_ref = new Regular_Interpolation_Format_body(p_literal);
			p_literal.parent = p_Regular_Interpolation_Format_body_ref;
			Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_2, p_Regular_Interpolation_Format_body_ref);
			return p_Regular_Interpolation_Format_body_ref;
		}

		//
		// create syntax tree node associated with production
		// Regular-Interpolation-Format-body: identifier

		//

		public Regular_Interpolation_Format_body Regular_Interpolation_Format_body_3 (identifier p_identifier)
		{
			Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body_ref = new Regular_Interpolation_Format_body(p_identifier);
			p_identifier.parent = p_Regular_Interpolation_Format_body_ref;
			Raise_Regular_Interpolation_Format_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Regular_Interpolation_Format_body.production_kind.g_Regular_Interpolation_Format_body_3, p_Regular_Interpolation_Format_body_ref);
			return p_Regular_Interpolation_Format_body_ref;
		}
		#endregion
	};
}
