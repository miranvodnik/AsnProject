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
	// class associated with syntax rule type-parameters-body
	//

	[DataContract]
	public class	type_parameters_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameters-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameters-body
		{
			g_type_parameters_body_1 = 1,	// attributes-optional type-parameter

		};
		#endregion
		#region production markers associated with the syntax rule type-parameters-body

		// markers associated with production: type-parameters-body -> attributes-optional type-parameter

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_type_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameters-body

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameters-body

		//
		// Constructor associated with the following production(s)
		// type-parameters-body -> attributes-optional type-parameter

		//

		public type_parameters_body (attributes_optional p_attributes_optional, type_parameter p_type_parameter) : base ((uint) ProductionID._type_parameters_body_ID, (uint) production_kind.g_type_parameters_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_type_parameter = p_type_parameter;
		}

		public type_parameters_body () { }

		// Copy constructor

		public type_parameters_body (type_parameters_body p_type_parameters_body) : base (p_type_parameters_body.id, p_type_parameters_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameters_body.appInfo;
			switch ((production_kind) p_type_parameters_body.kind)
			{
				case production_kind.g_type_parameters_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_attributes_optional = (p_type_parameters_body.m_attributes_optional != null) ? new attributes_optional (p_type_parameters_body.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_type_parameter = (p_type_parameters_body.m_type_parameter != null) ? new type_parameter (p_type_parameters_body.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameters_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameters_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_type_parameter?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameters-body

		// Content changing function(s) associated with production(s) of syntax rule type-parameters-body

		//
		// Content changing function associated with following production(s)
		// type-parameters-body -> attributes-optional type-parameter

		//

		public void change(attributes_optional p_attributes_optional, type_parameter p_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameters_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_type_parameter = p_type_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameters-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameters-body

		//
		// emit production tree node associated with any production of syntax rule type-parameters-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_parameters_body_1:
					// emit syntax tree node associated with production
					// type-parameters-body: attributes-optional type-parameter

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_type_parameter.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameters-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_parameters_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_parameters_body_1:
					// emit syntax tree node associated with production
					// type-parameters-body: attributes-optional type-parameter

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameters-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_parameters_body.production_kind kind = (type_parameters_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_parameters_body.production_kind.g_type_parameters_body_1:
					// traverse syntax tree node associated with production
					// type-parameters-body: attributes-optional type-parameter

						m_attributes_optional.Visit (visitor, appData);
						m_type_parameter.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_type_parameter?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-parameters-body
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_type_parameter = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameters-body

		// counter of all nodes associated with syntax rule type-parameters-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameters-body
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameters-body

		// delegate function (callback) prototype associated with syntax rule type-parameters-body
		public delegate bool type_parameters_body_Callback (SyntaxTreeCallbackReason reason, type_parameters_body.production_kind kind, type_parameters_body p_type_parameters_body);

		// event associated with syntax rule type-parameters-body
		public event type_parameters_body_Callback type_parameters_body_Event;

		// event trigger associated with syntax rule type-parameters-body
		public bool Raise_type_parameters_body_Event (SyntaxTreeCallbackReason reason, type_parameters_body.production_kind kind, type_parameters_body p_type_parameters_body)
		{
			bool? status = type_parameters_body_Event?.Invoke (reason, kind, p_type_parameters_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameters-body
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters-body
		//

		public void Traverse (type_parameters_body p_type_parameters_body)
		{
			if (p_type_parameters_body.isLocked())
				return;
			p_type_parameters_body.dolock();
			type_parameters_body.production_kind kind = (type_parameters_body.production_kind) p_type_parameters_body.kind;
			p_type_parameters_body.turn_reset ();
			if (Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_parameters_body))
			switch (kind)
			{
				case type_parameters_body.production_kind.g_type_parameters_body_1:
					// traverse syntax tree node associated with production
					// type-parameters-body: attributes-optional type-parameter

					if (Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameters_body))
						Traverse (p_type_parameters_body.m_attributes_optional);
					p_type_parameters_body.turn_inc ();
					if (Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameters_body))
						Traverse (p_type_parameters_body.m_type_parameter);
					p_type_parameters_body.turn_inc ();
					Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameters_body);
				break;
			}
			Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_parameters_body);
			p_type_parameters_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters-body
		//

		public void TraverseCommon (type_parameters_body p_type_parameters_body)
		{
			type_parameters_body.production_kind kind = (type_parameters_body.production_kind) p_type_parameters_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_parameters_body))
			switch (kind)
			{
				case type_parameters_body.production_kind.g_type_parameters_body_1:
					// traverse syntax tree node associated with production
					// type-parameters-body: attributes-optional type-parameter

						TraverseCommon (p_type_parameters_body.m_attributes_optional);
						TraverseCommon (p_type_parameters_body.m_type_parameter);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_parameters_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameters-body

		//
		// create syntax tree node associated with production
		// type-parameters-body: attributes-optional type-parameter

		//

		public type_parameters_body type_parameters_body_1 (attributes_optional p_attributes_optional, type_parameter p_type_parameter)
		{
			type_parameters_body p_type_parameters_body_ref = new type_parameters_body(p_attributes_optional, p_type_parameter);
			p_attributes_optional.parent = p_type_parameters_body_ref;
			p_type_parameter.parent = p_type_parameters_body_ref;
			Raise_type_parameters_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameters_body.production_kind.g_type_parameters_body_1, p_type_parameters_body_ref);
			return p_type_parameters_body_ref;
		}
		#endregion
	};
}
