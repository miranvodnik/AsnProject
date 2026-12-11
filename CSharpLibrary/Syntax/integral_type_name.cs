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
	// class associated with syntax rule integral-type-name
	//

	[DataContract]
	public class	integral_type_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule integral-type-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule integral-type-name
		{
			g_integral_type_name_1 = 1,	// type-name

		};
		#endregion
		#region production markers associated with the syntax rule integral-type-name

		// markers associated with production: integral-type-name -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule integral-type-name

		// Constructor declaration(s) associated with production(s) of syntax rule integral-type-name

		//
		// Constructor associated with the following production(s)
		// integral-type-name -> type-name

		//

		public integral_type_name (type_name p_type_name) : base ((uint) ProductionID._integral_type_name_ID, (uint) production_kind.g_integral_type_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		public integral_type_name () { }

		// Copy constructor

		public integral_type_name (integral_type_name p_integral_type_name) : base (p_integral_type_name.id, p_integral_type_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_integral_type_name.appInfo;
			switch ((production_kind) p_integral_type_name.kind)
			{
				case production_kind.g_integral_type_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_integral_type_name.m_type_name != null) ? new type_name (p_integral_type_name.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "integral_type_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new integral_type_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule integral-type-name

		// Content changing function(s) associated with production(s) of syntax rule integral-type-name

		//
		// Content changing function associated with following production(s)
		// integral-type-name -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_integral_type_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule integral-type-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule integral-type-name

		//
		// emit production tree node associated with any production of syntax rule integral-type-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_integral_type_name_1:
					// emit syntax tree node associated with production
					// integral-type-name: type-name

					s += m_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule integral-type-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "integral_type_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_integral_type_name_1:
					// emit syntax tree node associated with production
					// integral-type-name: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule integral-type-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule integral-type-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			integral_type_name.production_kind kind = (integral_type_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case integral_type_name.production_kind.g_integral_type_name_1:
					// traverse syntax tree node associated with production
					// integral-type-name: type-name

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
		// initialize object associated with syntax rule integral-type-name
		//

		public void _init ()
		{
			m_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule integral-type-name

		// counter of all nodes associated with syntax rule integral-type-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule integral-type-name
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule integral-type-name

		// delegate function (callback) prototype associated with syntax rule integral-type-name
		public delegate bool integral_type_name_Callback (SyntaxTreeCallbackReason reason, integral_type_name.production_kind kind, integral_type_name p_integral_type_name);

		// event associated with syntax rule integral-type-name
		public event integral_type_name_Callback integral_type_name_Event;

		// event trigger associated with syntax rule integral-type-name
		public bool Raise_integral_type_name_Event (SyntaxTreeCallbackReason reason, integral_type_name.production_kind kind, integral_type_name p_integral_type_name)
		{
			bool? status = integral_type_name_Event?.Invoke (reason, kind, p_integral_type_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule integral-type-name
		//
		// traverse syntax tree node associated with any production of syntax rule integral-type-name
		//

		public void Traverse (integral_type_name p_integral_type_name)
		{
			if (p_integral_type_name.isLocked())
				return;
			p_integral_type_name.dolock();
			integral_type_name.production_kind kind = (integral_type_name.production_kind) p_integral_type_name.kind;
			p_integral_type_name.turn_reset ();
			if (Raise_integral_type_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_integral_type_name))
			switch (kind)
			{
				case integral_type_name.production_kind.g_integral_type_name_1:
					// traverse syntax tree node associated with production
					// integral-type-name: type-name

					if (Raise_integral_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_integral_type_name))
						Traverse (p_integral_type_name.m_type_name);
					p_integral_type_name.turn_inc ();
					Raise_integral_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_integral_type_name);
				break;
			}
			Raise_integral_type_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_integral_type_name);
			p_integral_type_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule integral-type-name
		//

		public void TraverseCommon (integral_type_name p_integral_type_name)
		{
			integral_type_name.production_kind kind = (integral_type_name.production_kind) p_integral_type_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_integral_type_name))
			switch (kind)
			{
				case integral_type_name.production_kind.g_integral_type_name_1:
					// traverse syntax tree node associated with production
					// integral-type-name: type-name

						TraverseCommon (p_integral_type_name.m_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_integral_type_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule integral-type-name

		//
		// create syntax tree node associated with production
		// integral-type-name: type-name

		//

		public integral_type_name integral_type_name_1 (type_name p_type_name)
		{
			integral_type_name p_integral_type_name_ref = new integral_type_name(p_type_name);
			p_type_name.parent = p_integral_type_name_ref;
			Raise_integral_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type_name.production_kind.g_integral_type_name_1, p_integral_type_name_ref);
			return p_integral_type_name_ref;
		}
		#endregion
	};
}
