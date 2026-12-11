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
	// class associated with syntax rule secondary-constraints-body
	//

	[DataContract]
	public class	secondary_constraints_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule secondary-constraints-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule secondary-constraints-body
		{
			g_secondary_constraints_body_1 = 1,	// interface-type

			g_secondary_constraints_body_2 = 2,	// type-parameter

		};
		#endregion
		#region production markers associated with the syntax rule secondary-constraints-body

		// markers associated with production: secondary-constraints-body -> interface-type

		public enum production_marker_1 : ushort
		{
			m_interface_type,
			final
		};

		// markers associated with production: secondary-constraints-body -> type-parameter

		public enum production_marker_2 : ushort
		{
			m_type_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule secondary-constraints-body

		// Constructor declaration(s) associated with production(s) of syntax rule secondary-constraints-body

		//
		// Constructor associated with the following production(s)
		// secondary-constraints-body -> interface-type

		//

		public secondary_constraints_body (interface_type p_interface_type) : base ((uint) ProductionID._secondary_constraints_body_ID, (uint) production_kind.g_secondary_constraints_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_type = p_interface_type;
		}

		//
		// Constructor associated with the following production(s)
		// secondary-constraints-body -> type-parameter

		//

		public secondary_constraints_body (type_parameter p_type_parameter) : base ((uint) ProductionID._secondary_constraints_body_ID, (uint) production_kind.g_secondary_constraints_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameter = p_type_parameter;
		}

		public secondary_constraints_body () { }

		// Copy constructor

		public secondary_constraints_body (secondary_constraints_body p_secondary_constraints_body) : base (p_secondary_constraints_body.id, p_secondary_constraints_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_secondary_constraints_body.appInfo;
			switch ((production_kind) p_secondary_constraints_body.kind)
			{
				case production_kind.g_secondary_constraints_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_type = (p_secondary_constraints_body.m_interface_type != null) ? new interface_type (p_secondary_constraints_body.m_interface_type) : null) != null) m_interface_type.parent = this;
					break;
				case production_kind.g_secondary_constraints_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameter = (p_secondary_constraints_body.m_type_parameter != null) ? new type_parameter (p_secondary_constraints_body.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "secondary_constraints_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new secondary_constraints_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interface_type?.Dispose ();
			m_type_parameter?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule secondary-constraints-body

		// Content changing function(s) associated with production(s) of syntax rule secondary-constraints-body

		//
		// Content changing function associated with following production(s)
		// secondary-constraints-body -> interface-type

		//

		public void change(interface_type p_interface_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_secondary_constraints_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_type = p_interface_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// secondary-constraints-body -> type-parameter

		//

		public void change(type_parameter p_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_secondary_constraints_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameter = p_type_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule secondary-constraints-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interface_type != null) && m_interface_type.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule secondary-constraints-body

		//
		// emit production tree node associated with any production of syntax rule secondary-constraints-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_secondary_constraints_body_1:
					// emit syntax tree node associated with production
					// secondary-constraints-body: interface-type

					s += m_interface_type.Emit (depth - 1);
				break;
				case production_kind.g_secondary_constraints_body_2:
					// emit syntax tree node associated with production
					// secondary-constraints-body: type-parameter

					s += m_type_parameter.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule secondary-constraints-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "secondary_constraints_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_secondary_constraints_body_1:
					// emit syntax tree node associated with production
					// secondary-constraints-body: interface-type

					s += m_interface_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_secondary_constraints_body_2:
					// emit syntax tree node associated with production
					// secondary-constraints-body: type-parameter

					s += m_type_parameter.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule secondary-constraints-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			secondary_constraints_body.production_kind kind = (secondary_constraints_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_1:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: interface-type

						m_interface_type.Visit (visitor, appData);
				break;
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_2:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: type-parameter

						m_type_parameter.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interface_type?.reparent (this);
			m_type_parameter?.reparent (this);
		}

		//
		// initialize object associated with syntax rule secondary-constraints-body
		//

		public void _init ()
		{
			m_interface_type = null;
			m_type_parameter = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule secondary-constraints-body

		// counter of all nodes associated with syntax rule secondary-constraints-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule secondary-constraints-body
		[DataMember (Name = "m_interface_type")] public interface_type m_interface_type { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule secondary-constraints-body

		// delegate function (callback) prototype associated with syntax rule secondary-constraints-body
		public delegate bool secondary_constraints_body_Callback (SyntaxTreeCallbackReason reason, secondary_constraints_body.production_kind kind, secondary_constraints_body p_secondary_constraints_body);

		// event associated with syntax rule secondary-constraints-body
		public event secondary_constraints_body_Callback secondary_constraints_body_Event;

		// event trigger associated with syntax rule secondary-constraints-body
		public bool Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason reason, secondary_constraints_body.production_kind kind, secondary_constraints_body p_secondary_constraints_body)
		{
			bool? status = secondary_constraints_body_Event?.Invoke (reason, kind, p_secondary_constraints_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule secondary-constraints-body
		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints-body
		//

		public void Traverse (secondary_constraints_body p_secondary_constraints_body)
		{
			if (p_secondary_constraints_body.isLocked())
				return;
			p_secondary_constraints_body.dolock();
			secondary_constraints_body.production_kind kind = (secondary_constraints_body.production_kind) p_secondary_constraints_body.kind;
			p_secondary_constraints_body.turn_reset ();
			if (Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_secondary_constraints_body))
			switch (kind)
			{
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_1:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: interface-type

					if (Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_secondary_constraints_body))
						Traverse (p_secondary_constraints_body.m_interface_type);
					p_secondary_constraints_body.turn_inc ();
					Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_secondary_constraints_body);
				break;
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_2:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: type-parameter

					if (Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_secondary_constraints_body))
						Traverse (p_secondary_constraints_body.m_type_parameter);
					p_secondary_constraints_body.turn_inc ();
					Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_secondary_constraints_body);
				break;
			}
			Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_secondary_constraints_body);
			p_secondary_constraints_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints-body
		//

		public void TraverseCommon (secondary_constraints_body p_secondary_constraints_body)
		{
			secondary_constraints_body.production_kind kind = (secondary_constraints_body.production_kind) p_secondary_constraints_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_secondary_constraints_body))
			switch (kind)
			{
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_1:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: interface-type

						TraverseCommon (p_secondary_constraints_body.m_interface_type);
				break;
				case secondary_constraints_body.production_kind.g_secondary_constraints_body_2:
					// traverse syntax tree node associated with production
					// secondary-constraints-body: type-parameter

						TraverseCommon (p_secondary_constraints_body.m_type_parameter);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_secondary_constraints_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule secondary-constraints-body

		//
		// create syntax tree node associated with production
		// secondary-constraints-body: interface-type

		//

		public secondary_constraints_body secondary_constraints_body_1 (interface_type p_interface_type)
		{
			secondary_constraints_body p_secondary_constraints_body_ref = new secondary_constraints_body(p_interface_type);
			p_interface_type.parent = p_secondary_constraints_body_ref;
			Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, secondary_constraints_body.production_kind.g_secondary_constraints_body_1, p_secondary_constraints_body_ref);
			return p_secondary_constraints_body_ref;
		}

		//
		// create syntax tree node associated with production
		// secondary-constraints-body: type-parameter

		//

		public secondary_constraints_body secondary_constraints_body_2 (type_parameter p_type_parameter)
		{
			secondary_constraints_body p_secondary_constraints_body_ref = new secondary_constraints_body(p_type_parameter);
			p_type_parameter.parent = p_secondary_constraints_body_ref;
			Raise_secondary_constraints_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, secondary_constraints_body.production_kind.g_secondary_constraints_body_2, p_secondary_constraints_body_ref);
			return p_secondary_constraints_body_ref;
		}
		#endregion
	};
}
