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
	// class associated with syntax rule primary-constraint
	//

	[DataContract]
	public class	primary_constraint : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule primary-constraint
		public enum production_kind : ushort	// enumerated production(s) of syntax rule primary-constraint
		{
			g_primary_constraint_1 = 1,	// class-type

			g_primary_constraint_2 = 2,	// class

			g_primary_constraint_3 = 3,	// struct

			g_primary_constraint_4 = 4,	// unmanaged

		};
		#endregion
		#region production markers associated with the syntax rule primary-constraint

		// markers associated with production: primary-constraint -> class-type

		public enum production_marker_1 : ushort
		{
			m_class_type,
			final
		};

		// markers associated with production: primary-constraint -> class

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: primary-constraint -> struct

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: primary-constraint -> unmanaged

		public enum production_marker_4 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule primary-constraint

		// Constructor declaration(s) associated with production(s) of syntax rule primary-constraint

		//
		// Constructor associated with the following production(s)
		// primary-constraint -> class-type

		//

		public primary_constraint (class_type p_class_type) : base ((uint) ProductionID._primary_constraint_ID, (uint) production_kind.g_primary_constraint_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_class_type = p_class_type;
		}

		//
		// Constructor associated with the following production(s)
		// primary-constraint -> class

		// primary-constraint -> struct

		// primary-constraint -> unmanaged

		//

		public primary_constraint (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._primary_constraint_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_primary_constraint_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_class = p_token;
				break;
			case production_kind.g_primary_constraint_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_struct = p_token;
				break;
			case production_kind.g_primary_constraint_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_unmanaged = p_token;
				break;
			default:
				{
					string[] args = new string[] { "primary_constraint" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public primary_constraint () { }

		// Copy constructor

		public primary_constraint (primary_constraint p_primary_constraint) : base (p_primary_constraint.id, p_primary_constraint.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_primary_constraint.appInfo;
			switch ((production_kind) p_primary_constraint.kind)
			{
				case production_kind.g_primary_constraint_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class_type = (p_primary_constraint.m_class_type != null) ? new class_type (p_primary_constraint.m_class_type) : null) != null) m_class_type.parent = this;
					break;
				case production_kind.g_primary_constraint_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class = (p_primary_constraint.m_class != null) ? new SyntaxTreeToken (p_primary_constraint.m_class) : null) != null) m_class.parent = this;
					break;
				case production_kind.g_primary_constraint_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct = (p_primary_constraint.m_struct != null) ? new SyntaxTreeToken (p_primary_constraint.m_struct) : null) != null) m_struct.parent = this;
					break;
				case production_kind.g_primary_constraint_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unmanaged = (p_primary_constraint.m_unmanaged != null) ? new SyntaxTreeToken (p_primary_constraint.m_unmanaged) : null) != null) m_unmanaged.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "primary_constraint" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new primary_constraint (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_class_type?.Dispose ();
			m_class?.Dispose ();
			m_struct?.Dispose ();
			m_unmanaged?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule primary-constraint

		// Content changing function(s) associated with production(s) of syntax rule primary-constraint

		//
		// Content changing function associated with following production(s)
		// primary-constraint -> class-type

		//

		public void change(class_type p_class_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_constraint_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_class_type = p_class_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-constraint -> class

		// primary-constraint -> struct

		// primary-constraint -> unmanaged

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_primary_constraint_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_class = p_token;
				break;
			case production_kind.g_primary_constraint_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_struct = p_token;
				break;
			case production_kind.g_primary_constraint_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_unmanaged = p_token;
				break;
			default:
				{
					string[] args = new string[] { "primary_constraint" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule primary-constraint
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_class_type != null) && m_class_type.checkInclusion (element) ||
				(m_class != null) && m_class.checkInclusion (element) ||
				(m_struct != null) && m_struct.checkInclusion (element) ||
				(m_unmanaged != null) && m_unmanaged.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule primary-constraint

		//
		// emit production tree node associated with any production of syntax rule primary-constraint
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_primary_constraint_1:
					// emit syntax tree node associated with production
					// primary-constraint: class-type

					s += m_class_type.Emit (depth - 1);
				break;
				case production_kind.g_primary_constraint_2:
					// emit syntax tree node associated with production
					// primary-constraint: class

					s += m_class.Emit (depth - 1);
				break;
				case production_kind.g_primary_constraint_3:
					// emit syntax tree node associated with production
					// primary-constraint: struct

					s += m_struct.Emit (depth - 1);
				break;
				case production_kind.g_primary_constraint_4:
					// emit syntax tree node associated with production
					// primary-constraint: unmanaged

					s += m_unmanaged.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule primary-constraint
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "primary_constraint (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_primary_constraint_1:
					// emit syntax tree node associated with production
					// primary-constraint: class-type

					s += m_class_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_constraint_2:
					// emit syntax tree node associated with production
					// primary-constraint: class

					s += "class";
				break;
				case production_kind.g_primary_constraint_3:
					// emit syntax tree node associated with production
					// primary-constraint: struct

					s += "struct";
				break;
				case production_kind.g_primary_constraint_4:
					// emit syntax tree node associated with production
					// primary-constraint: unmanaged

					s += "unmanaged";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule primary-constraint

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule primary-constraint with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			primary_constraint.production_kind kind = (primary_constraint.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case primary_constraint.production_kind.g_primary_constraint_1:
					// traverse syntax tree node associated with production
					// primary-constraint: class-type

						m_class_type.Visit (visitor, appData);
				break;
				case primary_constraint.production_kind.g_primary_constraint_2:
					// traverse syntax tree node associated with production
					// primary-constraint: class

						m_class.Visit (visitor, appData);
				break;
				case primary_constraint.production_kind.g_primary_constraint_3:
					// traverse syntax tree node associated with production
					// primary-constraint: struct

						m_struct.Visit (visitor, appData);
				break;
				case primary_constraint.production_kind.g_primary_constraint_4:
					// traverse syntax tree node associated with production
					// primary-constraint: unmanaged

						m_unmanaged.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_class_type?.reparent (this);
			m_class?.reparent (this);
			m_struct?.reparent (this);
			m_unmanaged?.reparent (this);
		}

		//
		// initialize object associated with syntax rule primary-constraint
		//

		public void _init ()
		{
			m_class_type = null;
			m_class = null;
			m_struct = null;
			m_unmanaged = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule primary-constraint

		// counter of all nodes associated with syntax rule primary-constraint
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule primary-constraint
		[DataMember (Name = "m_class_type")] public class_type m_class_type { get; private set; }
		[DataMember (Name = "m_class")] public SyntaxTreeToken m_class { get; private set; }
		[DataMember (Name = "m_struct")] public SyntaxTreeToken m_struct { get; private set; }
		[DataMember (Name = "m_unmanaged")] public SyntaxTreeToken m_unmanaged { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule primary-constraint

		// delegate function (callback) prototype associated with syntax rule primary-constraint
		public delegate bool primary_constraint_Callback (SyntaxTreeCallbackReason reason, primary_constraint.production_kind kind, primary_constraint p_primary_constraint);

		// event associated with syntax rule primary-constraint
		public event primary_constraint_Callback primary_constraint_Event;

		// event trigger associated with syntax rule primary-constraint
		public bool Raise_primary_constraint_Event (SyntaxTreeCallbackReason reason, primary_constraint.production_kind kind, primary_constraint p_primary_constraint)
		{
			bool? status = primary_constraint_Event?.Invoke (reason, kind, p_primary_constraint);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule primary-constraint
		//
		// traverse syntax tree node associated with any production of syntax rule primary-constraint
		//

		public void Traverse (primary_constraint p_primary_constraint)
		{
			if (p_primary_constraint.isLocked())
				return;
			p_primary_constraint.dolock();
			primary_constraint.production_kind kind = (primary_constraint.production_kind) p_primary_constraint.kind;
			p_primary_constraint.turn_reset ();
			if (Raise_primary_constraint_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_primary_constraint))
			switch (kind)
			{
				case primary_constraint.production_kind.g_primary_constraint_1:
					// traverse syntax tree node associated with production
					// primary-constraint: class-type

					if (Raise_primary_constraint_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_constraint))
						Traverse (p_primary_constraint.m_class_type);
					p_primary_constraint.turn_inc ();
					Raise_primary_constraint_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_constraint);
				break;
				case primary_constraint.production_kind.g_primary_constraint_2:
					// traverse syntax tree node associated with production
					// primary-constraint: class

				break;
				case primary_constraint.production_kind.g_primary_constraint_3:
					// traverse syntax tree node associated with production
					// primary-constraint: struct

				break;
				case primary_constraint.production_kind.g_primary_constraint_4:
					// traverse syntax tree node associated with production
					// primary-constraint: unmanaged

				break;
			}
			Raise_primary_constraint_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_primary_constraint);
			p_primary_constraint.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule primary-constraint
		//

		public void TraverseCommon (primary_constraint p_primary_constraint)
		{
			primary_constraint.production_kind kind = (primary_constraint.production_kind) p_primary_constraint.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_primary_constraint))
			switch (kind)
			{
				case primary_constraint.production_kind.g_primary_constraint_1:
					// traverse syntax tree node associated with production
					// primary-constraint: class-type

						TraverseCommon (p_primary_constraint.m_class_type);
				break;
				case primary_constraint.production_kind.g_primary_constraint_2:
					// traverse syntax tree node associated with production
					// primary-constraint: class

						TraverseCommon (p_primary_constraint.m_class);
				break;
				case primary_constraint.production_kind.g_primary_constraint_3:
					// traverse syntax tree node associated with production
					// primary-constraint: struct

						TraverseCommon (p_primary_constraint.m_struct);
				break;
				case primary_constraint.production_kind.g_primary_constraint_4:
					// traverse syntax tree node associated with production
					// primary-constraint: unmanaged

						TraverseCommon (p_primary_constraint.m_unmanaged);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_primary_constraint);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule primary-constraint

		//
		// create syntax tree node associated with production
		// primary-constraint: class-type

		//

		public primary_constraint primary_constraint_1 (class_type p_class_type)
		{
			primary_constraint p_primary_constraint_ref = new primary_constraint(p_class_type);
			p_class_type.parent = p_primary_constraint_ref;
			Raise_primary_constraint_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_constraint.production_kind.g_primary_constraint_1, p_primary_constraint_ref);
			return p_primary_constraint_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-constraint: class

		//

		public primary_constraint primary_constraint_2 (SyntaxTreeToken p_token)
		{
			primary_constraint p_primary_constraint_ref = new primary_constraint(p_token, 2);
			p_token.parent = p_primary_constraint_ref;
			Raise_primary_constraint_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_constraint.production_kind.g_primary_constraint_2, p_primary_constraint_ref);
			return p_primary_constraint_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-constraint: struct

		//

		public primary_constraint primary_constraint_3 (SyntaxTreeToken p_token)
		{
			primary_constraint p_primary_constraint_ref = new primary_constraint(p_token, 3);
			p_token.parent = p_primary_constraint_ref;
			Raise_primary_constraint_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_constraint.production_kind.g_primary_constraint_3, p_primary_constraint_ref);
			return p_primary_constraint_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-constraint: unmanaged

		//

		public primary_constraint primary_constraint_4 (SyntaxTreeToken p_token)
		{
			primary_constraint p_primary_constraint_ref = new primary_constraint(p_token, 4);
			p_token.parent = p_primary_constraint_ref;
			Raise_primary_constraint_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_constraint.production_kind.g_primary_constraint_4, p_primary_constraint_ref);
			return p_primary_constraint_ref;
		}
		#endregion
	};
}
