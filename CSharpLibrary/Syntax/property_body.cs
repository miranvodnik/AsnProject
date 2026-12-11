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
	// class associated with syntax rule property-body
	//

	[DataContract]
	public class	property_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule property-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule property-body
		{
			g_property_body_1 = 1,	// '{' accessor-declarations '}' property-initializer-optional

			g_property_body_2 = 2,	// '=>' expression ';'

		};
		#endregion
		#region production markers associated with the syntax rule property-body

		// markers associated with production: property-body -> '{' accessor-declarations '}' property-initializer-optional

		public enum production_marker_1 : ushort
		{
			m_accessor_declarations,
			m_property_initializer_optional,
			final
		};

		// markers associated with production: property-body -> '=>' expression ';'

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule property-body

		// Constructor declaration(s) associated with production(s) of syntax rule property-body

		//
		// Constructor associated with the following production(s)
		// property-body -> '{' accessor-declarations '}' property-initializer-optional

		//

		public property_body (SyntaxTreeToken p_token, accessor_declarations p_accessor_declarations, SyntaxTreeToken p_token_1, property_initializer_optional p_property_initializer_optional) : base ((uint) ProductionID._property_body_ID, (uint) production_kind.g_property_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lcb = p_token;
			children[1] = m_accessor_declarations = p_accessor_declarations;
			children[2] = m_rcb = p_token_1;
			children[3] = m_property_initializer_optional = p_property_initializer_optional;
		}

		//
		// Constructor associated with the following production(s)
		// property-body -> '=>' expression ';'

		//

		public property_body (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._property_body_ID, (uint) production_kind.g_property_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lambda_op = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_semicolon = p_token_1;
		}

		public property_body () { }

		// Copy constructor

		public property_body (property_body p_property_body) : base (p_property_body.id, p_property_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_property_body.appInfo;
			switch ((production_kind) p_property_body.kind)
			{
				case production_kind.g_property_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lcb = (p_property_body.m_lcb != null) ? new SyntaxTreeToken (p_property_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_accessor_declarations = (p_property_body.m_accessor_declarations != null) ? new accessor_declarations (p_property_body.m_accessor_declarations) : null) != null) m_accessor_declarations.parent = this;
					if ((children [2] = m_rcb = (p_property_body.m_rcb != null) ? new SyntaxTreeToken (p_property_body.m_rcb) : null) != null) m_rcb.parent = this;
					if ((children [3] = m_property_initializer_optional = (p_property_body.m_property_initializer_optional != null) ? new property_initializer_optional (p_property_body.m_property_initializer_optional) : null) != null) m_property_initializer_optional.parent = this;
					break;
				case production_kind.g_property_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_property_body.m_lambda_op != null) ? new SyntaxTreeToken (p_property_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_expression = (p_property_body.m_expression != null) ? new expression (p_property_body.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_property_body.m_semicolon != null) ? new SyntaxTreeToken (p_property_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "property_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new property_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_accessor_declarations?.Dispose ();
			m_rcb?.Dispose ();
			m_property_initializer_optional?.Dispose ();
			m_lambda_op?.Dispose ();
			m_expression?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule property-body

		// Content changing function(s) associated with production(s) of syntax rule property-body

		//
		// Content changing function associated with following production(s)
		// property-body -> '{' accessor-declarations '}' property-initializer-optional

		//

		public void change(SyntaxTreeToken p_token, accessor_declarations p_accessor_declarations, SyntaxTreeToken p_token_1, property_initializer_optional p_property_initializer_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lcb = p_token;
			children [1] = m_accessor_declarations = p_accessor_declarations;
			children [2] = m_rcb = p_token_1;
			children [3] = m_property_initializer_optional = p_property_initializer_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// property-body -> '=>' expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule property-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_accessor_declarations != null) && m_accessor_declarations.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				(m_property_initializer_optional != null) && m_property_initializer_optional.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule property-body

		//
		// emit production tree node associated with any production of syntax rule property-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_property_body_1:
					// emit syntax tree node associated with production
					// property-body: '{' accessor-declarations '}' property-initializer-optional

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_accessor_declarations.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
					s += " ";
					s += m_property_initializer_optional.Emit (depth - 1);
				break;
				case production_kind.g_property_body_2:
					// emit syntax tree node associated with production
					// property-body: '=>' expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule property-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "property_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_property_body_1:
					// emit syntax tree node associated with production
					// property-body: '{' accessor-declarations '}' property-initializer-optional

					s += "lcb";
					s += ' ';
					s += m_accessor_declarations.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
					s += ' ';
					s += m_property_initializer_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_property_body_2:
					// emit syntax tree node associated with production
					// property-body: '=>' expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule property-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule property-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			property_body.production_kind kind = (property_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case property_body.production_kind.g_property_body_1:
					// traverse syntax tree node associated with production
					// property-body: '{' accessor-declarations '}' property-initializer-optional

						m_lcb.Visit (visitor, appData);
						m_accessor_declarations.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
						m_property_initializer_optional.Visit (visitor, appData);
				break;
				case property_body.production_kind.g_property_body_2:
					// traverse syntax tree node associated with production
					// property-body: '=>' expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_accessor_declarations?.reparent (this);
			m_rcb?.reparent (this);
			m_property_initializer_optional?.reparent (this);
			m_lambda_op?.reparent (this);
			m_expression?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule property-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_accessor_declarations = null;
			m_rcb = null;
			m_property_initializer_optional = null;
			m_lambda_op = null;
			m_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule property-body

		// counter of all nodes associated with syntax rule property-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule property-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_accessor_declarations")] public accessor_declarations m_accessor_declarations { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		[DataMember (Name = "m_property_initializer_optional")] public property_initializer_optional m_property_initializer_optional { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule property-body

		// delegate function (callback) prototype associated with syntax rule property-body
		public delegate bool property_body_Callback (SyntaxTreeCallbackReason reason, property_body.production_kind kind, property_body p_property_body);

		// event associated with syntax rule property-body
		public event property_body_Callback property_body_Event;

		// event trigger associated with syntax rule property-body
		public bool Raise_property_body_Event (SyntaxTreeCallbackReason reason, property_body.production_kind kind, property_body p_property_body)
		{
			bool? status = property_body_Event?.Invoke (reason, kind, p_property_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule property-body
		//
		// traverse syntax tree node associated with any production of syntax rule property-body
		//

		public void Traverse (property_body p_property_body)
		{
			if (p_property_body.isLocked())
				return;
			p_property_body.dolock();
			property_body.production_kind kind = (property_body.production_kind) p_property_body.kind;
			p_property_body.turn_reset ();
			if (Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_property_body))
			switch (kind)
			{
				case property_body.production_kind.g_property_body_1:
					// traverse syntax tree node associated with production
					// property-body: '{' accessor-declarations '}' property-initializer-optional

					if (Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_body))
						Traverse (p_property_body.m_accessor_declarations);
					p_property_body.turn_inc ();
					if (Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_body))
						Traverse (p_property_body.m_property_initializer_optional);
					p_property_body.turn_inc ();
					Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_body);
				break;
				case property_body.production_kind.g_property_body_2:
					// traverse syntax tree node associated with production
					// property-body: '=>' expression ';'

					if (Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_body))
						Traverse (p_property_body.m_expression);
					p_property_body.turn_inc ();
					Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_body);
				break;
			}
			Raise_property_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_property_body);
			p_property_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule property-body
		//

		public void TraverseCommon (property_body p_property_body)
		{
			property_body.production_kind kind = (property_body.production_kind) p_property_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_property_body))
			switch (kind)
			{
				case property_body.production_kind.g_property_body_1:
					// traverse syntax tree node associated with production
					// property-body: '{' accessor-declarations '}' property-initializer-optional

						TraverseCommon (p_property_body.m_lcb);
						TraverseCommon (p_property_body.m_accessor_declarations);
						TraverseCommon (p_property_body.m_rcb);
						TraverseCommon (p_property_body.m_property_initializer_optional);
				break;
				case property_body.production_kind.g_property_body_2:
					// traverse syntax tree node associated with production
					// property-body: '=>' expression ';'

						TraverseCommon (p_property_body.m_lambda_op);
						TraverseCommon (p_property_body.m_expression);
						TraverseCommon (p_property_body.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_property_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule property-body

		//
		// create syntax tree node associated with production
		// property-body: '{' accessor-declarations '}' property-initializer-optional

		//

		public property_body property_body_1 (SyntaxTreeToken p_token, accessor_declarations p_accessor_declarations, SyntaxTreeToken p_token_1, property_initializer_optional p_property_initializer_optional)
		{
			property_body p_property_body_ref = new property_body(p_token, p_accessor_declarations, p_token_1, p_property_initializer_optional);
			p_token.parent = p_property_body_ref;
			p_accessor_declarations.parent = p_property_body_ref;
			p_token_1.parent = p_property_body_ref;
			p_property_initializer_optional.parent = p_property_body_ref;
			Raise_property_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_body.production_kind.g_property_body_1, p_property_body_ref);
			return p_property_body_ref;
		}

		//
		// create syntax tree node associated with production
		// property-body: '=>' expression ';'

		//

		public property_body property_body_2 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			property_body p_property_body_ref = new property_body(p_token, p_expression, p_token_1);
			p_token.parent = p_property_body_ref;
			p_expression.parent = p_property_body_ref;
			p_token_1.parent = p_property_body_ref;
			Raise_property_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_body.production_kind.g_property_body_2, p_property_body_ref);
			return p_property_body_ref;
		}
		#endregion
	};
}
