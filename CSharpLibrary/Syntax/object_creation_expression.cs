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
	// class associated with syntax rule object-creation-expression
	//

	[DataContract]
	public class	object_creation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule object-creation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule object-creation-expression
		{
			g_object_creation_expression_1 = 1,	// new type '(' argument-list-optional ')' object-or-collection-initializer-optional

			g_object_creation_expression_2 = 2,	// new type object-or-collection-initializer

		};
		#endregion
		#region production markers associated with the syntax rule object-creation-expression

		// markers associated with production: object-creation-expression -> new type '(' argument-list-optional ')' object-or-collection-initializer-optional

		public enum production_marker_1 : ushort
		{
			m_type,
			m_argument_list_optional,
			m_object_or_collection_initializer_optional,
			final
		};

		// markers associated with production: object-creation-expression -> new type object-or-collection-initializer

		public enum production_marker_2 : ushort
		{
			m_type,
			m_object_or_collection_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule object-creation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule object-creation-expression

		//
		// Constructor associated with the following production(s)
		// object-creation-expression -> new type '(' argument-list-optional ')' object-or-collection-initializer-optional

		//

		public object_creation_expression (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_2, object_or_collection_initializer_optional p_object_or_collection_initializer_optional) : base ((uint) ProductionID._object_creation_expression_ID, (uint) production_kind.g_object_creation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_new = p_token;
			children[1] = m_type = p_type;
			children[2] = m_lrb = p_token_1;
			children[3] = m_argument_list_optional = p_argument_list_optional;
			children[4] = m_rrb = p_token_2;
			children[5] = m_object_or_collection_initializer_optional = p_object_or_collection_initializer_optional;
		}

		//
		// Constructor associated with the following production(s)
		// object-creation-expression -> new type object-or-collection-initializer

		//

		public object_creation_expression (SyntaxTreeToken p_token, type p_type, object_or_collection_initializer p_object_or_collection_initializer) : base ((uint) ProductionID._object_creation_expression_ID, (uint) production_kind.g_object_creation_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_new = p_token;
			children[1] = m_type = p_type;
			children[2] = m_object_or_collection_initializer = p_object_or_collection_initializer;
		}

		public object_creation_expression () { }

		// Copy constructor

		public object_creation_expression (object_creation_expression p_object_creation_expression) : base (p_object_creation_expression.id, p_object_creation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_object_creation_expression.appInfo;
			switch ((production_kind) p_object_creation_expression.kind)
			{
				case production_kind.g_object_creation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_new = (p_object_creation_expression.m_new != null) ? new SyntaxTreeToken (p_object_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_type = (p_object_creation_expression.m_type != null) ? new type (p_object_creation_expression.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_lrb = (p_object_creation_expression.m_lrb != null) ? new SyntaxTreeToken (p_object_creation_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [3] = m_argument_list_optional = (p_object_creation_expression.m_argument_list_optional != null) ? new argument_list_optional (p_object_creation_expression.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [4] = m_rrb = (p_object_creation_expression.m_rrb != null) ? new SyntaxTreeToken (p_object_creation_expression.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [5] = m_object_or_collection_initializer_optional = (p_object_creation_expression.m_object_or_collection_initializer_optional != null) ? new object_or_collection_initializer_optional (p_object_creation_expression.m_object_or_collection_initializer_optional) : null) != null) m_object_or_collection_initializer_optional.parent = this;
					break;
				case production_kind.g_object_creation_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_new = (p_object_creation_expression.m_new != null) ? new SyntaxTreeToken (p_object_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_type = (p_object_creation_expression.m_type != null) ? new type (p_object_creation_expression.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_object_or_collection_initializer = (p_object_creation_expression.m_object_or_collection_initializer != null) ? new object_or_collection_initializer (p_object_creation_expression.m_object_or_collection_initializer) : null) != null) m_object_or_collection_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "object_creation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new object_creation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_type?.Dispose ();
			m_lrb?.Dispose ();
			m_argument_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_object_or_collection_initializer_optional?.Dispose ();
			m_object_or_collection_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule object-creation-expression

		// Content changing function(s) associated with production(s) of syntax rule object-creation-expression

		//
		// Content changing function associated with following production(s)
		// object-creation-expression -> new type '(' argument-list-optional ')' object-or-collection-initializer-optional

		//

		public void change(SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_2, object_or_collection_initializer_optional p_object_or_collection_initializer_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_object_creation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_new = p_token;
			children [1] = m_type = p_type;
			children [2] = m_lrb = p_token_1;
			children [3] = m_argument_list_optional = p_argument_list_optional;
			children [4] = m_rrb = p_token_2;
			children [5] = m_object_or_collection_initializer_optional = p_object_or_collection_initializer_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// object-creation-expression -> new type object-or-collection-initializer

		//

		public void change(SyntaxTreeToken p_token, type p_type, object_or_collection_initializer p_object_or_collection_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_object_creation_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_new = p_token;
			children [1] = m_type = p_type;
			children [2] = m_object_or_collection_initializer = p_object_or_collection_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule object-creation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_argument_list_optional != null) && m_argument_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_object_or_collection_initializer_optional != null) && m_object_or_collection_initializer_optional.checkInclusion (element) ||
				(m_object_or_collection_initializer != null) && m_object_or_collection_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule object-creation-expression

		//
		// emit production tree node associated with any production of syntax rule object-creation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_object_creation_expression_1:
					// emit syntax tree node associated with production
					// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_object_or_collection_initializer_optional.Emit (depth - 1);
				break;
				case production_kind.g_object_creation_expression_2:
					// emit syntax tree node associated with production
					// object-creation-expression: new type object-or-collection-initializer

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_object_or_collection_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule object-creation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "object_creation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_object_creation_expression_1:
					// emit syntax tree node associated with production
					// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

					s += "new";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_object_or_collection_initializer_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_object_creation_expression_2:
					// emit syntax tree node associated with production
					// object-creation-expression: new type object-or-collection-initializer

					s += "new";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_object_or_collection_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule object-creation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule object-creation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			object_creation_expression.production_kind kind = (object_creation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case object_creation_expression.production_kind.g_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

						m_new.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_object_or_collection_initializer_optional.Visit (visitor, appData);
				break;
				case object_creation_expression.production_kind.g_object_creation_expression_2:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type object-or-collection-initializer

						m_new.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_object_or_collection_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_type?.reparent (this);
			m_lrb?.reparent (this);
			m_argument_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_object_or_collection_initializer_optional?.reparent (this);
			m_object_or_collection_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule object-creation-expression
		//

		public void _init ()
		{
			m_new = null;
			m_type = null;
			m_lrb = null;
			m_argument_list_optional = null;
			m_rrb = null;
			m_object_or_collection_initializer_optional = null;
			m_object_or_collection_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule object-creation-expression

		// counter of all nodes associated with syntax rule object-creation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule object-creation-expression
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_argument_list_optional")] public argument_list_optional m_argument_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_object_or_collection_initializer_optional")] public object_or_collection_initializer_optional m_object_or_collection_initializer_optional { get; private set; }
		[DataMember (Name = "m_object_or_collection_initializer")] public object_or_collection_initializer m_object_or_collection_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule object-creation-expression

		// delegate function (callback) prototype associated with syntax rule object-creation-expression
		public delegate bool object_creation_expression_Callback (SyntaxTreeCallbackReason reason, object_creation_expression.production_kind kind, object_creation_expression p_object_creation_expression);

		// event associated with syntax rule object-creation-expression
		public event object_creation_expression_Callback object_creation_expression_Event;

		// event trigger associated with syntax rule object-creation-expression
		public bool Raise_object_creation_expression_Event (SyntaxTreeCallbackReason reason, object_creation_expression.production_kind kind, object_creation_expression p_object_creation_expression)
		{
			bool? status = object_creation_expression_Event?.Invoke (reason, kind, p_object_creation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule object-creation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule object-creation-expression
		//

		public void Traverse (object_creation_expression p_object_creation_expression)
		{
			if (p_object_creation_expression.isLocked())
				return;
			p_object_creation_expression.dolock();
			object_creation_expression.production_kind kind = (object_creation_expression.production_kind) p_object_creation_expression.kind;
			p_object_creation_expression.turn_reset ();
			if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_object_creation_expression))
			switch (kind)
			{
				case object_creation_expression.production_kind.g_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

					if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression))
						Traverse (p_object_creation_expression.m_type);
					p_object_creation_expression.turn_inc ();
					if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression))
						Traverse (p_object_creation_expression.m_argument_list_optional);
					p_object_creation_expression.turn_inc ();
					if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression))
						Traverse (p_object_creation_expression.m_object_or_collection_initializer_optional);
					p_object_creation_expression.turn_inc ();
					Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression);
				break;
				case object_creation_expression.production_kind.g_object_creation_expression_2:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type object-or-collection-initializer

					if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression))
						Traverse (p_object_creation_expression.m_type);
					p_object_creation_expression.turn_inc ();
					if (Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression))
						Traverse (p_object_creation_expression.m_object_or_collection_initializer);
					p_object_creation_expression.turn_inc ();
					Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_creation_expression);
				break;
			}
			Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_object_creation_expression);
			p_object_creation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule object-creation-expression
		//

		public void TraverseCommon (object_creation_expression p_object_creation_expression)
		{
			object_creation_expression.production_kind kind = (object_creation_expression.production_kind) p_object_creation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_object_creation_expression))
			switch (kind)
			{
				case object_creation_expression.production_kind.g_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

						TraverseCommon (p_object_creation_expression.m_new);
						TraverseCommon (p_object_creation_expression.m_type);
						TraverseCommon (p_object_creation_expression.m_lrb);
						TraverseCommon (p_object_creation_expression.m_argument_list_optional);
						TraverseCommon (p_object_creation_expression.m_rrb);
						TraverseCommon (p_object_creation_expression.m_object_or_collection_initializer_optional);
				break;
				case object_creation_expression.production_kind.g_object_creation_expression_2:
					// traverse syntax tree node associated with production
					// object-creation-expression: new type object-or-collection-initializer

						TraverseCommon (p_object_creation_expression.m_new);
						TraverseCommon (p_object_creation_expression.m_type);
						TraverseCommon (p_object_creation_expression.m_object_or_collection_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_object_creation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule object-creation-expression

		//
		// create syntax tree node associated with production
		// object-creation-expression: new type '(' argument-list-optional ')' object-or-collection-initializer-optional

		//

		public object_creation_expression object_creation_expression_1 (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_2, object_or_collection_initializer_optional p_object_or_collection_initializer_optional)
		{
			object_creation_expression p_object_creation_expression_ref = new object_creation_expression(p_token, p_type, p_token_1, p_argument_list_optional, p_token_2, p_object_or_collection_initializer_optional);
			p_token.parent = p_object_creation_expression_ref;
			p_type.parent = p_object_creation_expression_ref;
			p_token_1.parent = p_object_creation_expression_ref;
			p_argument_list_optional.parent = p_object_creation_expression_ref;
			p_token_2.parent = p_object_creation_expression_ref;
			p_object_or_collection_initializer_optional.parent = p_object_creation_expression_ref;
			Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, object_creation_expression.production_kind.g_object_creation_expression_1, p_object_creation_expression_ref);
			return p_object_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// object-creation-expression: new type object-or-collection-initializer

		//

		public object_creation_expression object_creation_expression_2 (SyntaxTreeToken p_token, type p_type, object_or_collection_initializer p_object_or_collection_initializer)
		{
			object_creation_expression p_object_creation_expression_ref = new object_creation_expression(p_token, p_type, p_object_or_collection_initializer);
			p_token.parent = p_object_creation_expression_ref;
			p_type.parent = p_object_creation_expression_ref;
			p_object_or_collection_initializer.parent = p_object_creation_expression_ref;
			Raise_object_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, object_creation_expression.production_kind.g_object_creation_expression_2, p_object_creation_expression_ref);
			return p_object_creation_expression_ref;
		}
		#endregion
	};
}
