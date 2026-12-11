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
	// class associated with syntax rule interface-type
	//

	[DataContract]
	public class	interface_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-type
		{
			g_interface_type_1 = 1,	// type-name

		};
		#endregion
		#region production markers associated with the syntax rule interface-type

		// markers associated with production: interface-type -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-type

		// Constructor declaration(s) associated with production(s) of syntax rule interface-type

		//
		// Constructor associated with the following production(s)
		// interface-type -> type-name

		//

		public interface_type (type_name p_type_name) : base ((uint) ProductionID._interface_type_ID, (uint) production_kind.g_interface_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		public interface_type () { }

		// Copy constructor

		public interface_type (interface_type p_interface_type) : base (p_interface_type.id, p_interface_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_type.appInfo;
			switch ((production_kind) p_interface_type.kind)
			{
				case production_kind.g_interface_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_interface_type.m_type_name != null) ? new type_name (p_interface_type.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-type

		// Content changing function(s) associated with production(s) of syntax rule interface-type

		//
		// Content changing function associated with following production(s)
		// interface-type -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-type

		//
		// emit production tree node associated with any production of syntax rule interface-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_type_1:
					// emit syntax tree node associated with production
					// interface-type: type-name

					s += m_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_type_1:
					// emit syntax tree node associated with production
					// interface-type: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_type.production_kind kind = (interface_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_type.production_kind.g_interface_type_1:
					// traverse syntax tree node associated with production
					// interface-type: type-name

						m_type_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-type
		//

		public void _init ()
		{
			m_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-type

		// counter of all nodes associated with syntax rule interface-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-type
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-type

		// delegate function (callback) prototype associated with syntax rule interface-type
		public delegate bool interface_type_Callback (SyntaxTreeCallbackReason reason, interface_type.production_kind kind, interface_type p_interface_type);

		// event associated with syntax rule interface-type
		public event interface_type_Callback interface_type_Event;

		// event trigger associated with syntax rule interface-type
		public bool Raise_interface_type_Event (SyntaxTreeCallbackReason reason, interface_type.production_kind kind, interface_type p_interface_type)
		{
			bool? status = interface_type_Event?.Invoke (reason, kind, p_interface_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-type
		//
		// traverse syntax tree node associated with any production of syntax rule interface-type
		//

		public void Traverse (interface_type p_interface_type)
		{
			if (p_interface_type.isLocked())
				return;
			p_interface_type.dolock();
			interface_type.production_kind kind = (interface_type.production_kind) p_interface_type.kind;
			p_interface_type.turn_reset ();
			if (Raise_interface_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_type))
			switch (kind)
			{
				case interface_type.production_kind.g_interface_type_1:
					// traverse syntax tree node associated with production
					// interface-type: type-name

					if (Raise_interface_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_type))
						Traverse (p_interface_type.m_type_name);
					p_interface_type.turn_inc ();
					Raise_interface_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_type);
				break;
			}
			Raise_interface_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_type);
			p_interface_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-type
		//

		public void TraverseCommon (interface_type p_interface_type)
		{
			interface_type.production_kind kind = (interface_type.production_kind) p_interface_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_type))
			switch (kind)
			{
				case interface_type.production_kind.g_interface_type_1:
					// traverse syntax tree node associated with production
					// interface-type: type-name

						TraverseCommon (p_interface_type.m_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-type

		//
		// create syntax tree node associated with production
		// interface-type: type-name

		//

		public interface_type interface_type_1 (type_name p_type_name)
		{
			interface_type p_interface_type_ref = new interface_type(p_type_name);
			p_type_name.parent = p_interface_type_ref;
			Raise_interface_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_type.production_kind.g_interface_type_1, p_interface_type_ref);
			return p_interface_type_ref;
		}
		#endregion
	};
}
